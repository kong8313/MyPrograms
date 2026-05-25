using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize(Policy = "CatiInterviewerPolicy")]
    [ApiController]
    public class ChatsController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly IMessageService _messageService;

        public ChatsController(
            AuthService authService,
            DispatcherFactory dispatcherFactory,
            IMessageService messageService)
        {
            _authService = authService;
            _dispatcherFactory = dispatcherFactory;
            _messageService = messageService;
        }

        [Route("consoles/current/chats")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of available messages for interviewer.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<ChatPreviewData>>> GetChats()
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            var chatPreviews = await _messageService.GetChatPreviews(state.Person.CompanyId, state.Person.Id);

            return Ok(chatPreviews);
        }

        [Route("consoles/current/chats/onewaymessage")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of available messages for interviewer.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetOneWayMessages(string lastMessageId = "")
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            var supervisorMessages = await _messageService.GetOneWayMessages(state.Person.CompanyId, state.Person.Id, lastMessageId);

            return Ok(supervisorMessages);
        }

        [Route("consoles/current/chats/{id}")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of available 2 way messages for interviewer.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<ChatMessage>>> GetChatMessages(int id, [FromQuery] int? lastMessageId)
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            var chatMessages = await _messageService.GetChatMessages(state.Person.CompanyId, state.Person.Id, id, lastMessageId);

            return Ok(chatMessages);
        }

        [Route("consoles/current/chats/onewaymessage/seen")]
        [HttpPut]
        [SwaggerResponse(200, "Ok, messages updated.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<int>> MarkOneWayMessagesAsSeen()
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            var rowsAffected = await _messageService.MarkOneWayMessagesAsRead(state.Person.CompanyId, state.Person.Id);
            await GetDispatcher().RaiseEventAsync(new UpdateUnreadMessageCountEvent());

            return Ok(rowsAffected);
        }

        [Route("consoles/current/chats/{chatId}/messages/{messageId}/seen")]
        [HttpPut]
        [SwaggerResponse(200, "Ok, messages updated.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult> MarkTwoWayMessagesAsSeen(int chatId, int messageId)
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            await _messageService.MarkTwoWayMessageAsSeen(state.Person.CompanyId, state.Person.Id, chatId, messageId);
            await GetDispatcher().RaiseEventAsync(new UpdateUnreadMessageCountEvent());
            return Ok();
        }

        [Route("consoles/current/chats")]
        [HttpPost]
        [SwaggerResponse(200, "Ok, chat created.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<int>> CreateChatWithSupervisors([FromBody] ChatMessageData chat)
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }

            var titleForSupervisor = state.Person.Name;

            var newChatId = await _messageService.CreateChatWithSupervisors(state.Person.CompanyId, state.Person.Id, chat.Message, state.Person.Name, titleForSupervisor, state.Person.CallCenterId);

            return Ok(newChatId);
        }

        [HttpPost("consoles/current/chats/{chatId}/messages")]
        public async Task<ActionResult> AddMessage(int chatId, [FromBody] ChatMessageData message)
        {
            var state = await GetConsoleState();

            if (state == null)
            {
                return Unauthorized();
            }
            
            var hasAccess = await _messageService.CheckAccessToChat(state.Person.CompanyId, state.Person.Id, chatId);
            if (!hasAccess)
            {
                return BadRequest($"Interviewer with name \'{state.Person.Name}\' tried to add message to the chat he is not subscribed to.");
            }
            
            await _messageService.AddChatMessageAsync(state.Person.CompanyId, state.Person.Id, chatId, message.Message, state.Person.Name, state?.ConnectionState?.MessageBrokerRoutingKey);
            
            return NoContent();
        }


        private async Task<ConsoleState> GetConsoleState()
        {
            return (ConsoleState)HttpContext.Items["State"] ?? await GetDispatcher().GetAsync();
        }

        private IDispatcher GetDispatcher()
        {
            var (companyId, personId) = _authService.GetAuthInfoFromHttpContext(HttpContext);

            return _dispatcherFactory.Create(companyId, personId);
        }
    }
}
