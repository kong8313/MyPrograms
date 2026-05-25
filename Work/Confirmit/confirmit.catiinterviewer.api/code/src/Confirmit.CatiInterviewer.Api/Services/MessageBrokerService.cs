using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Events;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Confirmit.Common;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Confirmit.NetCore.Common;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class MessageBrokerService : IMessageBrokerService
    {
        private readonly IRabbitMqMessagePublisher _confirmitMessageBrokerPublisher;
        private readonly Channel<RabbitMqMessage> _messageChannel = Channel.CreateUnbounded<RabbitMqMessage>(new UnboundedChannelOptions { SingleReader = true });
        private readonly ILogger<MessageBrokerService> _logger;
        private readonly IConfirmitScopeContext _scopeContext;

        public const string ExchangeNameBBCC = "Confirmit.CatiInterviewer.Events";
        public const string ExchangeNameSupervisor = "Confirmit.CatiSupervisor.Events";
        private const string ExchangeNameBackendSqlTableUpdated = "Confirmit.Cati.Backend.SqlTableUpdated";

        public const string ConsoleStateChangedMessageType = "Console.StateChanged";
        public const string ConsoleChatUpdatedMessageType = "Console.ChatUpdated";
        private const string ConsoleHeartbeatMessageType = "Console.Heartbeat";

        public const string SupervisorChatUpdatedMessageType = "Supervisor.ChatUpdated";
        public const string SupervisorChatCreatedMessageType = "Supervisor.ChatCreated";
        public const string SupervisorMonitoringEventsMessageType = "Supervisor.MonitoringEvents";
        private const string SupervisorAudioMonitoringStatusChangedMessageType = "Supervisor.AudioMonitoringStatusChanged";

        private const string DefaultInterviewerMessageBrokerKey = "public.interviewer";
        private const string SupervisorMessageBrokerKey = "public.supervisor";
        private const string HeartbeatMessageBrokerKey = "public.heartbeat";

        public int PublishMessageMaxRetries { get; set; } = 25;
        private readonly TimeSpan PublishMessageRetryDelay = TimeSpan.FromMilliseconds(500);
        private readonly TimeSpan PublishMessageTimeout = TimeSpan.FromSeconds(60);

        public MessageBrokerService(IRabbitMqMessagePublisher confirmitMessageBrokerPublisher,
            ILogger<MessageBrokerService> logger,
            IConfirmitScopeContext scopeContext)
        {
            _confirmitMessageBrokerPublisher = confirmitMessageBrokerPublisher;
            _logger = logger;
            _scopeContext = scopeContext;
        }

        private static readonly JsonSerializerSettings CamelCaseSettings = new()
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore,
            Converters = { new StringEnumConverter(new CamelCaseNamingStrategy()) }
        };

        private record ConsoleStateChangedMessage(int CompanyId, int PersonId, JRaw ConsoleData = null)
        {
            [JsonIgnore]
            public int ConsoleDataETag { get; init; }
        }

        public void SendConsoleStateChangedNotification(int companyId, int personId, string messageBrokerRoutingKey, ConsoleData consoleData = null)
        {
            JRaw serializedConsoleData = null;
            int consoleDataETag = 0;

            if (consoleData != null)
            {
                serializedConsoleData = new JRaw(JsonConvert.SerializeObject(consoleData, CamelCaseSettings));
                consoleDataETag = consoleData.ETag;
            }

            var message = new ConsoleStateChangedMessage(companyId, personId, serializedConsoleData) { ConsoleDataETag = consoleDataETag };

            QueueMessage(new RabbitMqMessage(ExchangeNameBBCC, message, _scopeContext.CorrelationId, messageBrokerRoutingKey ?? DefaultInterviewerMessageBrokerKey, ConsoleStateChangedMessageType, companyId, personId));
        }

        private record NewMessageNotification(int CompanyId, int PersonId, bool IsChangedBySelf, int ChatId)
            : ConsoleStateChangedMessage(CompanyId, PersonId);

        public void SendInterviewerNewMessageNotification(int companyId, int personId, int chatId, string messageBrokerRoutingKey)
        {
            var notificationMessage = new NewMessageNotification(companyId, personId, true, chatId);

            QueueMessage(new RabbitMqMessage(ExchangeNameBBCC, notificationMessage, _scopeContext.CorrelationId, messageBrokerRoutingKey ?? DefaultInterviewerMessageBrokerKey, ConsoleChatUpdatedMessageType, companyId, personId));
        }

        private record NewMessageNotificationData(int CompanyId, int ChatId, IEnumerable<string> SubscribedSupervisors);

        public void SendSupervisorNewMessageNotification(int companyId, int chatId, IEnumerable<string> subscribedSupervisors)
        {
            var notificationMessage = new NewMessageNotificationData(companyId, chatId, subscribedSupervisors);
            QueueMessage(new RabbitMqMessage(ExchangeNameSupervisor, notificationMessage, _scopeContext.CorrelationId, SupervisorMessageBrokerKey, SupervisorChatUpdatedMessageType, companyId));
        }

        private record NewChatNotificationData(int CompanyId, int CallCenterId);

        public void SendChatCreatedNotificationToSupervisors(int companyId, int callCenterId)
        {
            var notificationMessage = new NewChatNotificationData(companyId, callCenterId);
            QueueMessage(new RabbitMqMessage(ExchangeNameSupervisor, notificationMessage, _scopeContext.CorrelationId, SupervisorMessageBrokerKey, SupervisorChatCreatedMessageType, companyId));
        }

        public void SendHeartbeatNotification()
        {
            QueueMessage(new RabbitMqMessage(ExchangeNameBBCC, null, _scopeContext.CorrelationId, HeartbeatMessageBrokerKey, ConsoleHeartbeatMessageType));
            QueueMessage(new RabbitMqMessage(ExchangeNameSupervisor, null, _scopeContext.CorrelationId, HeartbeatMessageBrokerKey, ConsoleHeartbeatMessageType));
        }

        private record LiveMonitoringEventData(int CompanyId, string MonitoringSessionId, IEnumerable<MonitoringEvent> Events);

        public void SendLiveMonitoringEvents(int companyId, long monitoringSessionId, IEnumerable<MonitoringEvent> events)
        {
            var eventsMessage = new LiveMonitoringEventData(companyId, monitoringSessionId.ToString(), events);

            var serializedMessage = JsonConvert.SerializeObject(eventsMessage, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });

            QueueMessage(new RabbitMqMessage(ExchangeNameSupervisor, serializedMessage, _scopeContext.CorrelationId, SupervisorMessageBrokerKey, SupervisorMonitoringEventsMessageType, companyId));
        }

        private record NewAudioMonitoringStatusChangedNotificationToSupervisorData(int CompanyId, int InterviewerId);

        public void SendAudioMonitoringStatusChangedToSupervisor(int companyId, int interviewerId)
        {
            var notificationMessage = new NewAudioMonitoringStatusChangedNotificationToSupervisorData(companyId, interviewerId);

            QueueMessage(new RabbitMqMessage(ExchangeNameSupervisor, notificationMessage, _scopeContext.CorrelationId, SupervisorMessageBrokerKey, SupervisorAudioMonitoringStatusChangedMessageType));
        }

        private record SqlTableUpdatedData(string TableName);

        public void SendSqlTableUpdatedNotification(int companyId, string tableName)
        {
            var notificationMessage = new SqlTableUpdatedData(tableName);
            QueueMessage(new RabbitMqMessage(ExchangeNameBackendSqlTableUpdated, notificationMessage, _scopeContext.CorrelationId, companyId.ToString(), null, companyId));
        }

        public async Task PublishAllMessages()
        {
            var reader = _messageChannel.Reader;

            var messages = new List<RabbitMqMessage>();
            while (reader.TryRead(out RabbitMqMessage message))
            {
                messages.Add(message);
            }

            messages = RemoveDuplicates(messages);

            var messagesForInterviewers = messages.Where(x => x.Exchange == ExchangeNameBBCC).ToList();
            var otherMessages = messages.Where(x => x.Exchange != ExchangeNameBBCC).ToList();
            
            await PublishInternal(messagesForInterviewers, enablePublisherConfirmations: true);
            
            // With publisher confirms, RabbitMQ acks a publish only after the message has been successfully enqueued
            // (and for quorum queues, replicated to a quorum). If one of the matched queues is unavailable, the broker
            // can’t complete the operation, so the confirm may hang — blocking the publisher when waiting for confirms.
            
            // So here we keep confirmations disabled for non-interviewer messages to avoid the risc of publishing being blocked
            // due to any of supervisor or backend queues being a ghost queue.
            await PublishInternal(otherMessages, enablePublisherConfirmations: false);
        }

        private async Task PublishInternal(List<RabbitMqMessage> messages, bool enablePublisherConfirmations)
        {
            var isPublishSuccessful = false;
            var publishTimer = Stopwatch.StartNew();
            
            for (var retries = 0; !isPublishSuccessful; retries++)
            {
                try
                {
                    await _confirmitMessageBrokerPublisher.PublishAll(messages, enablePublisherConfirmations);
                    isPublishSuccessful = true;
                }
                catch (Exception ex)
                {
                    if (retries >= PublishMessageMaxRetries || publishTimer.Elapsed > PublishMessageTimeout)
                    {
                        throw;
                    }
                    _logger.LogWarning(ex, $"Could not publish messages to RabbitMQ. Attempt #{retries + 1}.");
                    await Task.Delay(PublishMessageRetryDelay);
                }
            }
        }

        private static List<RabbitMqMessage> RemoveDuplicates(List<RabbitMqMessage> messages)
        {
            var stateChangedMessages = messages.Where(x => x.TypeName == ConsoleStateChangedMessageType);
            var otherMessages = messages.Where(x => x.TypeName != ConsoleStateChangedMessageType);

            var distinctStateChangedMessages = stateChangedMessages
                .GroupBy(x => new { x.CompanyId, x.PersonId, x.Exchange, x.Topic })
                .Select(g => g.OrderByDescending(x => (x.Message as ConsoleStateChangedMessage)?.ConsoleDataETag ?? 0).First());

            return otherMessages.Concat(distinctStateChangedMessages).ToList();
        }

        private void QueueMessage(RabbitMqMessage message)
        {
            var writer = _messageChannel.Writer;
            var result = writer.TryWrite(message);

            if (!result)
            {
                _logger.LogError($"Could not add RabbitMQ message to the queue: {JsonConvert.SerializeObject(message)}");
            }
        }
    }
}
