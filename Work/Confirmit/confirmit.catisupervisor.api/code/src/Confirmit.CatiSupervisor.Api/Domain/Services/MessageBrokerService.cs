using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.NetCore.Common;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class MessageBrokerService(
        IExchangeMessageEmitter exchangeMessageEmitter,
        IConfirmitScopeContext scopeContext)
        : IMessageBrokerService
    {
        private const string ExchangeNameSupervisor = "Confirmit.CatiSupervisor.Events";
        private const string ExchangeNameBBCC = "Confirmit.CatiInterviewer.Events";
        private const string SupervisorChatUpdatedMessageType = "Supervisor.ChatUpdated";
        private const string SupervisorAllChatsUpdatedMessageType = "Supervisor.AllChatsUpdated";
        private const string ChatCreatedMessageType = "Supervisor.ChatCreated";
        private const string ConsoleChatUpdatedMessageType = "Console.ChatUpdated";

        private const string SupervisorMessageBrokerKey = "public.supervisor";

        public static void Register(IServiceCollection services)
        {
            services.AddExchangeMessageEmitter();
            
            services.AddExchangeAndEmitterForMessage<NewMessageToSupervisorNotificationData>(ExchangeNameSupervisor);
            services.AddExchangeAndEmitterForMessage<NewChatNotificationToSupervisorData>(ExchangeNameSupervisor);
            services.AddExchangeAndEmitterForMessage<NewChatNotificationToSupervisorData>(ExchangeNameSupervisor);
            
            services.AddExchangeAndEmitterForMessage<NewMessageToInterviewerNotificationData>(ExchangeNameBBCC);
        }

        private record NewMessageToSupervisorNotificationData(
            int CompanyId,
            int ChatId,
            List<string> SubscribedSupervisors);

        public async Task SendChatChangedNotificationToSupervisors(int companyId, int chatId, List<string> subscribedSupervisors)
        {
            var message = new NewMessageToSupervisorNotificationData(companyId, chatId, subscribedSupervisors);

            await PublishToSupervisorExchange(message, SupervisorChatUpdatedMessageType);
        }

        private record NewChatNotificationToSupervisorData(
            int CompanyId,
            int CallCenterId,
            bool CreatedBySupervisor = false);

        public async Task SendChatCreatedNotificationToSupervisors(int companyId, int callCenterId)
        {
            var message = new NewChatNotificationToSupervisorData(companyId, callCenterId, true);

            await PublishToSupervisorExchange(message, ChatCreatedMessageType);
        }

        public record NewMessageToInterviewerNotificationData(
            int CompanyId,
            int PersonId,
            int ChatId,
            string Message,
            string SenderName,
            DateTime ChatCreationDate,
            ChatCreatorType ChatCreatorType);

        public async Task SendChatChangedNotificationToInterviewer(int companyId, int personId, int chatId, string message, string senderName, DateTime chatCreationDate, ChatCreatorType chatCreatorType)
        {
            var notificationMessage = new NewMessageToInterviewerNotificationData(companyId, personId, chatId, message,
                senderName, chatCreationDate, chatCreatorType);

            await PublishToBBCCExchange(notificationMessage, ConsoleChatUpdatedMessageType);
        }

        public async Task SendAllChatsChangedNotificationToSupervisors(int companyId, int callCenterId)
        {
            var message = new NewChatNotificationToSupervisorData(companyId, callCenterId);
            await PublishToSupervisorExchange(message, SupervisorAllChatsUpdatedMessageType);
        }

        private async Task PublishToSupervisorExchange<T>(T message, string messageType) where T : class
        {
            await exchangeMessageEmitter.Emit(ExchangeNameSupervisor, message,
                new MessageCorrelationId(scopeContext), SupervisorMessageBrokerKey, messageType,
                CancellationToken.None);
        }
        
        private async Task PublishToBBCCExchange<T>(T message, string messageType) where T : class
        {
            await exchangeMessageEmitter.Emit(ExchangeNameBBCC, message,
                new MessageCorrelationId(scopeContext), SupervisorMessageBrokerKey, messageType,
                CancellationToken.None);
        }
    }
}