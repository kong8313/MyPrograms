using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Interviewers
{
    public class ChatService : IChatService
    {
        private readonly ChatQueries _chatQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly IMessageBrokerService _messageBrokerService;
        private readonly SystemSettingsProvider _systemSettingsProvider;

        public ChatService(ChatQueries chatQueries,
            InterviewersQueries interviewersQueries,
            IMessageBrokerService messageBrokerService,
            SystemSettingsProvider systemSettingsProvider)
        {
            _chatQueries = chatQueries;
            _interviewersQueries = interviewersQueries;
            _messageBrokerService = messageBrokerService;
            _systemSettingsProvider = systemSettingsProvider;
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, string personName, int chatId)
        {
            var messages = await _chatQueries.GetChatMessages(companyId, personName, chatId);
            var lastMessageSeenId = await _chatQueries.GetLastSeenMessageId(companyId, personName, chatId);
            return messages.Select(message => new ChatMessage()
            {
                Id = message.Id,
                Body = message.Body,
                CreateTime = message.Date,
                Source = message.SenderFullName,
                IsSeen = lastMessageSeenId == null ? false : message.Id <= lastMessageSeenId,
                IsSenderSelf = message.IsSenderSelf
            });
        }

        public async Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, string personName, int chatId, int specificMessageId)
        {
            var messages = await _chatQueries.GetChatMessagesAfterSpecific(companyId, personName, chatId, specificMessageId);
            var lastMessageSeenId = await _chatQueries.GetLastSeenMessageId(companyId, personName, chatId);
            return messages.Select(message => new ChatMessage()
            {
                Id = message.Id,
                Body = message.Body,
                CreateTime = message.Date,
                Source = message.SenderFullName,
                IsSeen = lastMessageSeenId == null ? false : message.Id <= lastMessageSeenId,
                IsSenderSelf = message.IsSenderSelf
            });
        }

        public async Task<IEnumerable<ChatInterviewerModel>> GetInterviewers(int companyId, int callCenterId, string name)
        {
            return await _interviewersQueries.SearchInterviewersByName(companyId, callCenterId, name);
        }

        public async Task<IEnumerable<ChatPreview>> GetChats(int companyId, string personName, int callCenterId)
        {
            var chats = await _chatQueries.GetChatsWithLastMessage(companyId, personName, callCenterId);
            return chats.Select(chat => new ChatPreview()
            {
                Body = chat.Body,
                CreateTime = chat.Date,
                ChatId = chat.ChatId,
                Source = chat.ChatTitle,
                IsSeen = chat.IsResolved || !chat.IsWaitingResponseFromSupervisor && (chat.IsSeen ?? true),
                CreatorType = chat.CreatorType,
                ChatCreationDate = chat.ChatCreationDate,
            });
        }

        public async Task MarkMessageAsSeen(int companyId, string personName, int chatId, int messageId)
        {
            await _chatQueries.MarkMessageAsSeen(companyId, personName, chatId, messageId);
        }

        public async Task AddChatMessage(int companyId, string userName, int chatId, string message, string senderFullName)
        {
            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var newMessageId = await _chatQueries.AddNewMessage(companyId, userName, chatId, message, senderFullName);
                await _chatQueries.SubscribeSupervisorToConversation(companyId, userName, chatId);
                await _chatQueries.UpdateReadMessage(companyId, userName, chatId, newMessageId);
                await _chatQueries.SetChatResolvedStatus(companyId, chatId, false);

                transaction.Complete();
            }

            var chatInfo = await GetChatCreationInfo(companyId, chatId);

            var interviewerId = await GetInterviewerIdForChat(companyId, chatId);
            var subscribedSupervisors = (await _chatQueries.GetSubscribedSupervisorNamesForSpecificChat(companyId, chatId)).Where(x => x != userName).ToList();
            await _messageBrokerService.SendChatChangedNotificationToSupervisors(companyId, chatId, subscribedSupervisors);
            if (_systemSettingsProvider.ConsoleMessaging && _systemSettingsProvider.ConsoleTwoWayMessaging)
            {
                await _messageBrokerService.SendChatChangedNotificationToInterviewer(companyId, interviewerId, chatId, message, senderFullName, chatInfo.CreationDate, chatInfo.CreatorType);
            }
        }

        public async Task<int> GetInterviewerIdForChat(int companyId, int chatId)
        {
            return await _chatQueries.GetInterviewerIdForChat(companyId, chatId);
        }

        public async Task<int> CreateChatWithInterviewer(int companyId, int interviewerId, string supervisorName, string initialMessage, string senderFullName, string titleForSupervisor, int callCenterId)
        {
            int chatId;
            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                chatId = await _chatQueries.CreateChat(companyId, interviewerId, titleForSupervisor, callCenterId);
                var newMessageId = await _chatQueries.AddNewMessage(companyId, supervisorName, chatId, initialMessage, senderFullName);
                await _chatQueries.SubscribeSupervisorToConversation(companyId, supervisorName, chatId);
                await _chatQueries.UpdateReadMessage(companyId, supervisorName, chatId, newMessageId);
                await _chatQueries.AddInterviewerToConversation(companyId, interviewerId, chatId);

                transaction.Complete();
            }

            var chatInfo = await GetChatCreationInfo(companyId, chatId);

            await _messageBrokerService.SendChatCreatedNotificationToSupervisors(companyId, callCenterId);
            if (_systemSettingsProvider.ConsoleMessaging && _systemSettingsProvider.ConsoleTwoWayMessaging)
            {
                // Used to show message popup
                await _messageBrokerService.SendChatChangedNotificationToInterviewer(companyId, interviewerId, chatId, initialMessage, senderFullName, chatInfo.CreationDate, chatInfo.CreatorType);
            }

            return chatId;
        }

        public async Task<int> GetNotSeenMessageCount(int companyId, string personName, int callCenterId)
        {
            return await _chatQueries.GetNotSeenMessageCount(companyId, personName, callCenterId);
        }

        private async Task<ChatInfo> GetChatCreationInfo(int companyId, int chatId)
        {
            return await _chatQueries.GetChatCreationInfo(companyId, chatId);
        }

        public async Task MarkChatAsResolved(int companyId, int chatId, int callCenterId)
        {
            await _chatQueries.SetChatResolvedStatus(companyId, chatId, true);
            await _messageBrokerService.SendAllChatsChangedNotificationToSupervisors(companyId, callCenterId);
        }

        public async Task MarkAllChatsAsResolved(int companyId, int callCenterId)
        {
            await _chatQueries.MarkAllChatsAsResolved(companyId, callCenterId);
            await _messageBrokerService.SendAllChatsChangedNotificationToSupervisors(companyId, callCenterId);
        }
    }
}
