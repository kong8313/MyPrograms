using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Xunit;
using Xunit.Sdk;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public class MessageBrokerPublishServiceTest: IAsyncLifetime
    {
        private readonly CancellationToken _token = new CancellationTokenSource().Token;
        private readonly MemoryLogger<MessageBrokerPublishService> _messageBrokerPublishLogger;
        private readonly MemoryLogger<MessageBrokerService> _messageBrokerServiceLogger;
        private readonly MemoryRabbitMqMessagePublisher _rabbitMqPublisher;
        private readonly MessageBrokerService _messageBrokerService;
        private readonly MessageBrokerPublishService _messageBrokerPublishService;
        private readonly string messageBrokerRoutingKey = "public.test";
        public MessageBrokerPublishServiceTest()
        {
            _messageBrokerPublishLogger = new MemoryLogger<MessageBrokerPublishService>();
            _messageBrokerServiceLogger = new MemoryLogger<MessageBrokerService>();
            _rabbitMqPublisher = new MemoryRabbitMqMessagePublisher();
            _messageBrokerService = new MessageBrokerService(_rabbitMqPublisher, _messageBrokerServiceLogger, new MemoryConfirmitScopeContext());
            _messageBrokerPublishService = new MessageBrokerPublishService(_messageBrokerService, _messageBrokerPublishLogger);
        }

        public async ValueTask InitializeAsync()
        {
            await _messageBrokerPublishService.StartAsync(_token);
        }

        [Fact]
        public async Task QueuedMessagesArePublishedSuccessfully_StopService_NoMoreMessages()
        {
            _messageBrokerService.SendChatCreatedNotificationToSupervisors(0, 0);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameSupervisor, MessageBrokerService.SupervisorChatCreatedMessageType);

            _messageBrokerService.SendConsoleStateChangedNotification(0, 0, messageBrokerRoutingKey);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleStateChangedMessageType);

            _messageBrokerService.SendInterviewerNewMessageNotification(0, 0, 0, messageBrokerRoutingKey);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleChatUpdatedMessageType);

            _messageBrokerService.SendSupervisorNewMessageNotification(0, 0, new List<string>());
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameSupervisor, MessageBrokerService.SupervisorChatUpdatedMessageType);

            // Stopping service
            await _messageBrokerPublishService.StopAsync(_token);

            var currentMessageCount = _rabbitMqPublisher.PublishedMessages.Count;
            _messageBrokerService.SendSupervisorNewMessageNotification(0, 0, new List<string>());

            await Task.Delay(300);

            var newMessageCount = _rabbitMqPublisher.PublishedMessages.Count;
            // Check no new messages are sent after service stopped
            Assert.Equal(currentMessageCount, newMessageCount);
        }
        
        [Fact]
        public async Task DuplicateStateChangedMessagesRemoved()
        {
            _messageBrokerService.SendConsoleStateChangedNotification(1, 35, messageBrokerRoutingKey);
            _messageBrokerService.SendConsoleStateChangedNotification(1, 35, messageBrokerRoutingKey);
            _messageBrokerService.SendConsoleStateChangedNotification(1, 35, messageBrokerRoutingKey);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleStateChangedMessageType);

            var messageCount = _rabbitMqPublisher.PublishedMessages.Count;
            Assert.Equal(1, messageCount);
        }
        
        [Fact]
        public async Task DifferentStateChangedMessagesNotRemoved()
        {
            _messageBrokerService.SendConsoleStateChangedNotification(1, 35, messageBrokerRoutingKey);
            _messageBrokerService.SendConsoleStateChangedNotification(1, 45, messageBrokerRoutingKey);
            _messageBrokerService.SendConsoleStateChangedNotification(2, 35, messageBrokerRoutingKey);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleStateChangedMessageType);

            var messageCount = _rabbitMqPublisher.PublishedMessages.Count;
            Assert.Equal(3, messageCount);
        }
        
        [Fact]
        public async Task DuplicateChatUpdatedMessagesNotRemoved()
        {
            _messageBrokerService.SendInterviewerNewMessageNotification(1, 35, 2, messageBrokerRoutingKey);
            _messageBrokerService.SendInterviewerNewMessageNotification(1, 35, 2, messageBrokerRoutingKey);
            _messageBrokerService.SendInterviewerNewMessageNotification(1, 35, 2, messageBrokerRoutingKey);
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleChatUpdatedMessageType);

            var messageCount = _rabbitMqPublisher.PublishedMessages.Count;
            Assert.Equal(3, messageCount);
        }

        [Fact]
        public async Task ErrorOnPublish_Retry_Success()
        {
            _rabbitMqPublisher.CustomPublish = () => throw new Exception();

            _messageBrokerService.SendChatCreatedNotificationToSupervisors(0, 0);

            await Task.Delay(300);

            Assert.NotEmpty(_messageBrokerServiceLogger.Warnings);
            Assert.Equal("Could not publish messages to RabbitMQ. Attempt #1.", _messageBrokerServiceLogger.Warnings[0]);

            // Fix rabbitMQ
            _rabbitMqPublisher.CustomPublish = null;
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameSupervisor, MessageBrokerService.SupervisorChatCreatedMessageType);
        }

        [Fact]
        public async Task ErrorOnPublish_AllRetryFailed_Error_NewMessagesSuccess()
        {
            _messageBrokerService.PublishMessageMaxRetries = 1;

            _rabbitMqPublisher.CustomPublish = () => throw new Exception();

            _messageBrokerService.SendChatCreatedNotificationToSupervisors(0, 0);

            while (_messageBrokerServiceLogger.Warnings.Count != _messageBrokerService.PublishMessageMaxRetries)
            {
                await Task.Delay(500);
            }

            await Task.Delay(1000);

            Assert.NotEmpty(_messageBrokerPublishLogger.Errors);
            Assert.Equal("Could not publish messages to RabbitMQ.", _messageBrokerPublishLogger.Errors[0]);

            Assert.Empty(_rabbitMqPublisher.PublishedMessages);

            // Even though publishing failed, the publish loop heartbeat should still be updated,
            // ensuring the liveness health check does not kill the pod during RMQ outages.
            var heartbeatAge = DateTimeOffset.UtcNow - PublishLoopHeartbeatTracker.LastIterationUtc;
            Assert.True(heartbeatAge.TotalSeconds < 10, "PublishLoopHeartbeatTracker should be updated even when publishing fails.");

            // Fix rabbitMQ
            _rabbitMqPublisher.CustomPublish = null;
            _messageBrokerService.SendConsoleStateChangedNotification(0, 0, "public.test");
            await WaitForMessagePublished(MessageBrokerService.ExchangeNameBBCC, MessageBrokerService.ConsoleStateChangedMessageType);
        }

        private async Task WaitForMessagePublished(string exchangeType, string messageType)
        {
            var timeoutMilliseconds = 100000;
            var deadline = DateTime.UtcNow.Add(TimeSpan.FromMilliseconds(timeoutMilliseconds));
            var done = false;

            while (!done)
            {
                if (DateTime.UtcNow >= deadline)
                {
                    throw new XunitException("RabbitMQ message was not published in time");
                }

                await Task.Delay(TimeSpan.FromMilliseconds(100));

                var message = _rabbitMqPublisher.PublishedMessages.LastOrDefault();

                if (message != null && messageType == message.TypeName && exchangeType == message.Exchange)
                {
                    done = true;
                }
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _messageBrokerPublishService.StopAsync(_token);
        }
    }
}
