using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IChats
    {
        [Get("/chats")]
        Task<IEnumerable<ChatPreview>> GetChats(int callCenterId);
        [Post("/chats")]
        Task<int> CreateChatWithInterviewer(NewChatInfo chat);
        [Post("/chats/{id}/messages")]
        Task AddMessage(int id, MessageInfo message);
        [Get("/chats/{id}")]
        Task<IEnumerable<ChatMessage>> GetChatMessages(int id);
        [Get("/chats/interviewers")]
        Task<IEnumerable<ChatInterviewerModel>> GetInterviewersForNewChat(int callCenterId, string name);
        [Get("/chats/messages/notSeenCount")]
        Task<int> GetUnreadMessageCount(int callCenterId);
        [Put("/chats")]
        Task UpdateChat(UpdateChatInfo updateChatInfo);
    }
}
