using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IMessageService
    {
        Task<IEnumerable<ChatPreviewData>> GetChatPreviews(int companyId, int personId);
        Task<IEnumerable<ChatMessage>> GetOneWayMessages(int companyId, int personId, string specificMessageId);
        Task<int> MarkOneWayMessagesAsRead(int companyId, int personId);
        Task<IEnumerable<ChatMessage>> GetChatMessages(int companyId, int personId, int chatId, int? scpecificMessageId);
        Task MarkTwoWayMessageAsSeen(int companyId, int id, int chatId, int messageId);
        Task<bool> CheckAccessToChat(int companyId, int senderId, int chatId);
        Task AddChatMessageAsync(int companyId, int senderId, int chatId, string message, string senderFullName, string messageBrokerRoutingKey);
        Task<int> CreateChatWithSupervisors(int companyId, int interviewerId, string initialMessage, string name, string titleForSupervisor, int callCenterId);
    }
}
