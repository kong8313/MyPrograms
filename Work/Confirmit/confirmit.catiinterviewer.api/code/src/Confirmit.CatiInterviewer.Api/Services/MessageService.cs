using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessagesQueries _messagesQueries;
        private readonly MessagingSettingsProvider _messagingSettingsProvider;
        private readonly IMessageBrokerService _messageBrokerService;

        public MessageService(
            IMessagesQueries messagesQueries,
            MessagingSettingsProvider messagingSettingsProvider,
            IMessageBrokerService messageBrokerService)
        {
            _messagesQueries = messagesQueries;
            _messagingSettingsProvider = messagingSettingsProvider;
            _messageBrokerService = messageBrokerService;
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId)
        {
            var messages = await _messagesQueries.GetChatMessages(companyId, personId, chatId);
            var lastMessageSeenId = await _messagesQueries.GetLastSeenMessageId(companyId, personId, chatId);
            return messages.Select(message =>
            {
                message.IsSeen = lastMessageSeenId == null ? false : message.Id <= lastMessageSeenId;
                return message;
            });
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, int personId, int chatId, int lastMessageId)
        {
            var messages = await _messagesQueries.GetChatMessagesAfterSpecific(companyId, personId, chatId, lastMessageId);
            var lastMessageSeenId = await _messagesQueries.GetLastSeenMessageId(companyId, personId, chatId);
            return messages.Select(message =>
            {
                message.IsSeen = lastMessageSeenId == null ? false : message.Id <= lastMessageSeenId;
                return message;
            });
        }

        public async Task<ChatPreviewData> GetLastOneWayMessage(int companyId, int personId)
        {
            var message = await _messagesQueries.GetLastOneWayMessage(companyId, personId);

            if (message != null)
            {
                return new ChatPreviewData()
                {
                    Id = message.Id,
                    CreateTime = message.CreateTime,
                    Body = message.Body,
                    IsOneWay = true,
                    IsSeen = message.IsSeen ?? false,
                };
            }
            return null;
        }

        public async Task<IEnumerable<ChatMessage>> GetOneWayMessagesAfterSpecific(int companyId, int personId, string lastMessageId)
        {
            return await _messagesQueries.GetOneWayMessagesAfterSpecific(companyId, personId, lastMessageId);
        }

        public async Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId)
        {
            return await _messagesQueries.GetOneWayMessages(companyId, personId);
        }

        public async Task<IEnumerable<ChatPreviewData>> GetSubscribedChats(int companyId, int personId)
        {
            return await _messagesQueries.GetSubscribedChats(companyId, personId);
        }

        public async Task<int> MarkOneWayMessagesAsRead(int companyId, int personId)
        {
            return await _messagesQueries.MarkOneWayMessagesAsRead(companyId, personId);
        }

        public async Task MarkTwoWayMessageAsSeen(int companyId, int personId, int chatId, int messageId)
        {

            var isTwoWayMessagingEnabled = _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

            if (isTwoWayMessagingEnabled)
            {
                await _messagesQueries.MarkTwoWayMessagesAsRead(companyId, personId, chatId, messageId);
            }
        }

        public async Task<bool> CheckAccessToChat(int companyId, int personId, int chatId)
        {
            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);
            var isTwoWayMessagingEnabled = isMessagingEnabled && _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

            if (isMessagingEnabled && isTwoWayMessagingEnabled)
            {
                return await _messagesQueries.CheckInterviewerHasAccessToConversation(companyId, personId, chatId);
            }

            return true;
        }

        public async Task AddChatMessageAsync(int companyId, int personId, int chatId, string message, string senderFullName, string messageBrokerRoutingKey)
        {
            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);
            var isTwoWayMessagingEnabled = isMessagingEnabled && _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

            if (isMessagingEnabled && isTwoWayMessagingEnabled)
            {
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var newMessageId = await _messagesQueries.AddNewMessage(companyId, personId, chatId, senderFullName, message);
                    await _messagesQueries.UpdateReadMessage(companyId, personId, chatId, newMessageId);
                    await _messagesQueries.MakeChatUnresolved(companyId, chatId);
                    transaction.Complete();
                }

                var subscribedSupervisors = await _messagesQueries.GetSubscribedSupervisorNamesForSpecificChat(companyId, chatId);
                _messageBrokerService.SendInterviewerNewMessageNotification(companyId, personId, chatId, messageBrokerRoutingKey);
                _messageBrokerService.SendSupervisorNewMessageNotification(companyId, chatId, subscribedSupervisors);
            }
        }

        public async Task<int> CreateChatWithSupervisors(int companyId, int interviewerId, string initialMessage, string interviewerName, string titleForSupervisor, int callCenterId)
        {
            var chatId = 0;

            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);
            var isTwoWayMessagingEnabled = isMessagingEnabled && _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

            if (isMessagingEnabled && isTwoWayMessagingEnabled)
            {
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    chatId = await _messagesQueries.CreateChat(companyId, interviewerId, titleForSupervisor, callCenterId);
                    var newMessageId = await _messagesQueries.AddNewMessage(companyId, interviewerId, chatId, interviewerName, initialMessage);
                    await _messagesQueries.AddInterviewerToConversation(companyId, interviewerId, chatId, newMessageId);

                    transaction.Complete();
                }

                _messageBrokerService.SendChatCreatedNotificationToSupervisors(companyId, callCenterId);
            }
            return chatId;
        }

        public async Task<IEnumerable<ChatPreviewData>> GetChatPreviews(int companyId, int personId)
        {
            var result = new List<ChatPreviewData>();

            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);

            if (isMessagingEnabled)
            {
                var lastSupervisorMessage = await GetLastOneWayMessage(companyId, personId);

                if (lastSupervisorMessage != null)
                {
                    result.Add(lastSupervisorMessage);
                }

                var isTwoWayMessagingEnabled = _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

                if (isTwoWayMessagingEnabled)
                {
                    var twoWayMessages = await GetSubscribedChats(companyId, personId);
                    result.AddRange(twoWayMessages);
                }
            }

            return result;
        }

        public async Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId, string specificMessageId)
        {
            IEnumerable<ChatMessage> supervisorMessages = new List<ChatMessage>();

            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);

            if (isMessagingEnabled)
            {
                if (string.IsNullOrEmpty(specificMessageId))
                {
                    supervisorMessages = await GetOneWayMessages(companyId, personId);
                }
                else
                {
                    supervisorMessages = await GetOneWayMessagesAfterSpecific(companyId, personId, specificMessageId);
                }
            }
            return supervisorMessages;
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId, int? scpecificMessageId)
        {
            IEnumerable<ChatMessage> chatMessages = new List<ChatMessage>(); ;

            var isMessagingEnabled = _messagingSettingsProvider.GetIsMessagingEnabled(companyId);
            var isTwoWayMessagingEnabled = isMessagingEnabled && _messagingSettingsProvider.GetIsTwoWayMessagingEnabled(companyId);

            if (isMessagingEnabled && isTwoWayMessagingEnabled)
            {
                if (scpecificMessageId == null)
                {
                    chatMessages = await GetChatMessages(companyId, personId, chatId);
                }
                else
                {
                    chatMessages = await GetChatMessagesAfterSpecific(companyId, personId, chatId, scpecificMessageId ?? 0);
                }
            }

            return chatMessages;
        }
    }
}
