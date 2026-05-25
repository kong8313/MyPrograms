using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize(Policy = "CatiInterviewerPolicy")]
    [ApiController]
    public class TransferController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly ICallTransferQueries _callTransferQueries;
        private readonly ISystemSettingsCache _systemSettings;
        
        public TransferController(
            AuthService authService,
            DispatcherFactory dispatcherFactory,
            ICallTransferQueries callTransferQueries,
            ISystemSettingsCache systemSettings)
        {
            _authService = authService;
            _dispatcherFactory = dispatcherFactory;
            _callTransferQueries = callTransferQueries;
            _systemSettings = systemSettings;
        }

        [Route("consoles/current/transfer/internaltargets")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of available tragets for internal transferring.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<InternalTransferTarget>>> GetInternalTransferTargets()
        {
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            if (!(state.ActiveOperation() is InterviewingOperationController.State operationState) || state.Telephony.Dialer == null)
                return BadRequest(new MessageData { Message = MessageCode.WrongInterviewingState });

            var companyId = state.Person.CompanyId;
            var allowTransferToAssignedSurveysOnly = _systemSettings.Get("Console.AllowTransferToAssignedSurveysOnly", companyId, false);
            var result = await _callTransferQueries.GetInternalTransferTargets(
                companyId, state.Person.Id, operationState.Survey.Id, state.Telephony.Dialer.DialType, allowTransferToAssignedSurveysOnly, state.Person.CallCenterId);
            
            return Ok(result);
        }

        [Route("consoles/current/transfer/externaltargets")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of available tragets for external transferring.")]
        [SwaggerResponse(400, "Bad request.")]
        [SwaggerResponse(401, "Unauthorized, console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<ExternalTransferTarget>>> GetExternalTransferTargets()
        {
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            if (!(state.ActiveOperation() is InterviewingOperationController.State operationState))
                return BadRequest(new MessageData { Message = MessageCode.WrongInterviewingState });

            var result = await _callTransferQueries.GetExternalTransferTargets(state.Person.CompanyId, operationState.Survey.Id);

            return Ok(result);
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
