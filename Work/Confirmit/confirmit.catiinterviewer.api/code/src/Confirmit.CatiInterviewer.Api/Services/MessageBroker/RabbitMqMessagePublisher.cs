using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Logging;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker
{
    // Implementation of batch publish and confirms based on this tutorial:
    // https://www.rabbitmq.com/tutorials/tutorial-seven-dotnet#strategy-2-publishing-messages-in-batches
    // https://github.com/rabbitmq/rabbitmq-tutorials/blob/main/dotnet/PublisherConfirms/PublisherConfirms.cs
    public class RabbitMqMessagePublisher(IRabbitMqConnectionProvider connectionProvider, ILogger<RabbitMqMessagePublisher> logger) : IRabbitMqMessagePublisher
    {
        private const int MaxConcurrentConfirmations = 256;
        private const int BatchSize = MaxConcurrentConfirmations / 2;
        private readonly TimeSpan _confirmTimeout = TimeSpan.FromSeconds(2);

        public async Task PublishAll(List<RabbitMqMessage> messages, bool enablePublisherConfirmations)
        {
            if (messages.Count == 0)
            {
                return;
            }

            var connection = await connectionProvider.GetConnection();
            await using var channel = await connection.CreateChannelAsync(
                new CreateChannelOptions(
                    publisherConfirmationsEnabled: enablePublisherConfirmations,
                    publisherConfirmationTrackingEnabled: enablePublisherConfirmations, 
                    new ThrottlingRateLimiter(MaxConcurrentConfirmations)
            ));

            var publishTasks = new List<(RabbitMqMessage, ValueTask, Stopwatch)>();

            using var cts = new CancellationTokenSource(_confirmTimeout);
            
            foreach (var message in messages)
            {
                var properties = new BasicProperties
                {
                    CorrelationId = message.CorrelationId,
                    Type = message.TypeName ?? message.Exchange
                };

                var serializedMessage = message.Message as string ?? JsonConvert.SerializeObject(message.Message);

                var body = Encoding.UTF8.GetBytes(serializedMessage);
                    
                var publishTask = channel.BasicPublishAsync(message.Exchange, message.Topic, false,
                    properties, new ReadOnlyMemory<byte>(body), cts.Token);
                
                publishTasks.Add((message, publishTask, Stopwatch.StartNew()));
                
                if (publishTasks.Count >= BatchSize)
                {
                    await AwaitPublishes(publishTasks);
                    publishTasks.Clear();
                }
            }
            
            // Await any remaining tasks in case message count was not evenly divisible by batch size.
            await AwaitPublishes(publishTasks);
        }
        
        private async Task AwaitPublishes(List<(RabbitMqMessage Message, ValueTask Task, Stopwatch PublishDuration)> publishTasks)
        {
            foreach (var pt in publishTasks)
            {
                await pt.Task;

                InterviewingMetrics.RabbitMqMessagePublished(pt.Message.WaitTime.TotalMilliseconds, pt.PublishDuration.ElapsedMilliseconds);
                
                using (logger.BeginScope(LoggingFieldsProvider.GetRabbitMqPublishingLoggingFields(
                           pt.Message.CorrelationId, pt.PublishDuration.ElapsedMilliseconds, pt.Message.CompanyId, pt.Message.PersonId)))
                {
                    logger.LogInformation(
                        "Published RabbitMQ message {MessageTypeName}; Topic: {MessageTopic}; WaitTime: {MessageWaitTime}",
                        pt.Message.TypeName, pt.Message.Topic, (long)pt.Message.WaitTime.TotalMilliseconds);
                }
            }
        }
    }
}
