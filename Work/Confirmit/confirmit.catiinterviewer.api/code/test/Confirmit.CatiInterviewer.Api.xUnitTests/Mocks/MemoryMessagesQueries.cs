using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryMessagesQueries : IMessagesQueries
    {
        private readonly TestContext _context;

        public MemoryMessagesQueries(TestContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId)
        {
            return Task.FromResult(_context.Messages.Where(x => x.Value.Data.OneWayMessage == true).OrderBy(x => x.Value.Id).Select(x => ConvertToChatMessage(x.Value)));
        }

        public Task<int> GetOneWayMessagesUnreadCount(int companyId, int personId)
        {
            return Task.FromResult(_context.Messages.Where(x => x.Value.Data.IsSeen == false).Count());
        }

        public Task<int> MarkOneWayMessagesAsRead(int companyId, int personId)
        {
            throw new NotImplementedException();
        }

        Task<ChatMessage> IMessagesQueries.GetLastOneWayMessage(int companyId, int personId)
        {
            return Task.FromResult(ConvertToChatMessage(_context.Messages.OrderBy(x => x.Value.Id).FirstOrDefault().Value));
        }

        private ChatMessage ConvertToChatMessage(MessageRef value)
        {
            if (value == null)
                return null;

            return new ChatMessage()
            {
                Id = value.Data.Id,
                Body = value.Data.Body,
                Source = value.Data.SupervisorName,
                IsSeen = value.Data.IsSeen,
            };
        }

        public Task<IEnumerable<ChatMessage>> GetOneWayMessagesAfterSpecific(int companyId, int personId, string lastMessageId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId)
        {
            throw new NotImplementedException();
        }

        public Task<int?> GetLastSeenMessageId(int companyId, int personId, int chatId)
        {
            throw new NotImplementedException();
        }

        public Task MarkTwoWayMessagesAsRead(int companyId, int personId, int chatId, int messageId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ChatPreviewData>> GetSubscribedChats(int companyId, int personId)
        {
            return Task.FromResult(new List<ChatPreviewData>() as IEnumerable<ChatPreviewData>);
        }


        public Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, int personId, int chatId, int specificMessageId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CheckInterviewerHasAccessToConversation(int companyId, int personId, int chatId)
        {
            throw new NotImplementedException();
        }

        public Task<int> AddNewMessage(int companyId, int personId, int chatId, string senderFullName, string message)
        {
            throw new NotImplementedException();
        }

        public Task UpdateReadMessage(int companyId, int personId, int chatId, int messageId)
        {
            throw new NotImplementedException();
        }

        public Task AddInterviewerToConversation(int companyId, int interviewerId, int chatId, int newMessageId)
        {
            throw new NotImplementedException();
        }

        public Task MakeChatUnresolved(int companyId, int chatId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<string>> GetSubscribedSupervisorNamesForSpecificChat(int companyId, int chatId)
        {
            throw new NotImplementedException();
        }

        public Task<int> CreateChat(int companyId, int interviewerId, string titleForSupervisor, int callCenterId)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetTwoWayMessagesUnreadCount(int companyId, int personId)
        {
            return Task.FromResult(0);
        }
    }
}
