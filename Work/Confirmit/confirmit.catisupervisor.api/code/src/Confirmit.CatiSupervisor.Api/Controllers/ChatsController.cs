using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services.Interviewers;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessInterviewersPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class ChatsController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IChatService _chatService;
        public ChatsController(IUserInfoProvider userInfoProvider, IChatService chatService)
        {
            _userInfoProvider = userInfoProvider;
            _chatService = chatService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatPreview>>> GetChats([FromQuery] int callCenterId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var userName = _userInfoProvider.UserName;
            var result = await _chatService.GetChats(companyId, userName, callCenterId);
            return Ok(result);
        }

        [HttpGet("interviewers")]
        public async Task<ActionResult<IEnumerable<ChatInterviewerModel>>> GetInterviewersForNewChat([FromQuery] int callCenterId, [FromQuery] string name)
        {
            var companyId = _userInfoProvider.CompanyId;
            var interviewers = await _chatService.GetInterviewers(companyId, callCenterId, name);
            return Ok(interviewers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetChatMessages(int id, [FromQuery] int? lastMessageId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var userName = _userInfoProvider.UserName;
            IEnumerable<ChatMessage> chatMessages;
            if (lastMessageId == null)
            {
                chatMessages = await _chatService.GetChatMessages(companyId, userName, id);
            }
            else
            {
                chatMessages = await _chatService.GetChatMessagesAfterSpecific(companyId, userName, id, lastMessageId ?? 0);
            }

            return Ok(chatMessages);
        }

        [HttpGet("messages/notSeenCount")]
        public async Task<ActionResult<int>> GetNotSeenMessageCount([FromQuery] int callCenterId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var userName = _userInfoProvider.UserName;
            var count = await _chatService.GetNotSeenMessageCount(companyId, userName, callCenterId);
            return Ok(count);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateChatWithInterviewer([FromBody] NewChatInfo chat)
        {
            var supervisorName = _userInfoProvider.UserName;
            var fullName = string.IsNullOrEmpty(_userInfoProvider.FullName.Trim()) ? supervisorName : _userInfoProvider.FullName;
            var companyId = _userInfoProvider.CompanyId;

            var newChatId = await _chatService.CreateChatWithInterviewer(companyId, chat.InterviewerId, supervisorName, chat.InitialMessage, fullName, chat.TitleForSupervisor, chat.CallCenterId);

            return Ok(newChatId);
        }

        [HttpPost("{chatId}/messages")]
        public async Task<ActionResult> AddMessage(int chatId, [FromBody] MessageInfo message)
        {
            var userName = _userInfoProvider.UserName;
            var companyId = _userInfoProvider.CompanyId;
            var fullName = string.IsNullOrEmpty(_userInfoProvider.FullName.Trim()) ? userName : _userInfoProvider.FullName;
            await _chatService.AddChatMessage(companyId, userName, chatId, message.Message, fullName);

            return Ok();
        }


        [HttpPut("{chatId}/messages/{messageId}/seen")]
        public async Task<ActionResult> MarkMessageAsSeen(int chatId, int messageId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var userName = _userInfoProvider.UserName;
            await _chatService.MarkMessageAsSeen(companyId, userName, chatId, messageId);
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> UpdateChat([FromBody] UpdateChatInfo updateChatInfo)
        {
            var companyId = _userInfoProvider.CompanyId;

            if (updateChatInfo.IsResolved)
            {
                if (updateChatInfo.ChatId != null)
                {
                    await _chatService.MarkChatAsResolved(companyId, updateChatInfo.ChatId.GetValueOrDefault(), updateChatInfo.CallCenterId);
                }
                else
                {
                    await _chatService.MarkAllChatsAsResolved(companyId, updateChatInfo.CallCenterId);
                }
            }

            return Ok();
        }
    }
}
