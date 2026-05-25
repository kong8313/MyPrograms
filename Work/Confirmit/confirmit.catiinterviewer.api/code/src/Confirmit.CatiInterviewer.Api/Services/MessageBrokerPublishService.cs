using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class MessageBrokerPublishService : IHostedService
    {
        private readonly IMessageBrokerService _messageBrokerService;
        private CancellationTokenSource _cancellationTokenSource;
        private Task _messagePublishingTask;
        private readonly ILogger<MessageBrokerPublishService> _logger;

        public MessageBrokerPublishService(IMessageBrokerService messageBrokerService,
            ILogger<MessageBrokerPublishService> logger)
        {
            _messageBrokerService = messageBrokerService;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = _cancellationTokenSource.Token;

            _messagePublishingTask = Task.Factory.StartNew(async () =>
            {
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        await PublishAllMessages();
                        await Task.Delay(TimeSpan.FromMilliseconds(200), token);
                    }

                }
                catch (TaskCanceledException)
                {
                }
            }, TaskCreationOptions.LongRunning).Unwrap();

            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                _logger.LogError("No time left for graceful shutdown.");
            }
            await _cancellationTokenSource.CancelAsync();
            await _messagePublishingTask;
            // Publish remaining messages if any left
            await PublishAllMessages();
        }

        private async Task PublishAllMessages()
        {
            try
            {
                await _messageBrokerService.PublishAllMessages();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not publish messages to RabbitMQ.");
            }
            finally
            {
                // Signal that the publish loop is alive (not deadlocked).
                // This is checked by the liveness health check.
                PublishLoopHeartbeatTracker.MarkLoopIterationCompleted();
            }
        }
    }
}
