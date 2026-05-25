using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IMessagesQueries
    {
        Task<ChatMessage> GetLastOneWayMessage(int companyId, int personId);
        Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId);
        Task<IEnumerable<ChatMessage>> GetOneWayMessagesAfterSpecific(int companyId, int personId, string specificMessageId);
        Task<int> MarkOneWayMessagesAsRead(int companyId, int personId);
        Task<int> GetOneWayMessagesUnreadCount(int companyId, int personId);
        Task<int> GetTwoWayMessagesUnreadCount(int companyId, int personId);
        Task<IEnumerable<ChatPreviewData>> GetSubscribedChats(int companyId, int personId);
        Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId);
        Task<int?> GetLastSeenMessageId(int companyId, int personId, int chatId);
        Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, int personId, int chatId, int specificMessageId);
        Task MarkTwoWayMessagesAsRead(int companyId, int personId, int chatId, int messageId);
        Task<bool> CheckInterviewerHasAccessToConversation(int companyId, int personId, int chatId);
        Task<int> AddNewMessage(int companyId, int personId, int chatId, string senderFullName, string message);
        Task UpdateReadMessage(int companyId, int personId, int chatId, int messageId);
        Task<int> CreateChat(int companyId, int interviewerId, string titleForSupervisor, int callCenterId);
        Task AddInterviewerToConversation(int companyId, int interviewerId, int chatId, int newMessageId);
        Task MakeChatUnresolved(int companyId, int chatId);
        Task<IEnumerable<string>> GetSubscribedSupervisorNamesForSpecificChat(int companyId, int chatId);
    }
}
