using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Interviewers
{
    public interface IChatService
    {
        Task<IEnumerable<ChatPreview>> GetChats(int companyId, string personName, int callCenterId);
        Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, string personName, int chatId);
        Task<IEnumerable<ChatMessage>> GetChatMessagesAfterSpecific(int companyId, string personName, int chatId, int specificMessageId);
        Task MarkMessageAsSeen(int companyId, string personName, int chatId, int messageId);
        Task<IEnumerable<ChatInterviewerModel>> GetInterviewers(int companyId, int callCenterId, string name);
        Task AddChatMessage(int companyId, string userName, int chatId, string message, string senderFullName);
        Task<int> GetInterviewerIdForChat(int companyId, int chatId);
        Task<int> CreateChatWithInterviewer(int companyId, int interviewerId, string supervisorName, string initialMessage, string fullName, string titleForSupervisor, int callCenterId);
        Task<int> GetNotSeenMessageCount(int companyId, string userName, int callCenterId);
        Task MarkChatAsResolved(int companyId, int chatId, int callCenterId);
        Task MarkAllChatsAsResolved(int companyId, int callCenterId);
    }
}
