using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Authorization;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Common.Exceptions;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize()]
    [ApiController]
    public class ConsolesController : BaseStateController 
    {
        private readonly ILogger<ConsolesController> _logger;
        private readonly PasswordManager _passwordManager;
        private readonly ConsoleStateService _consoleStateService;
        private readonly JwtTokenService _jwtTokenService;
        private readonly IInterviewService _interviewService;
        private readonly SurveyService _surveyService;
        private readonly DomainProvider _domainProvider;
        private readonly IEventService _eventService;
        private readonly ICompanyQueries _companyQueries;
        private readonly IInterviewListService _interviewListService;
        private readonly InterviewingSettingsProvider _interviewingSettingsProvider;
        private readonly IPersonService _personService;
        private readonly IPerformanceMetricsService _performanceMetricsService;
        private readonly ActivityLoggerHelper _activityLoggerHelper;

        public ConsolesController(
            ILogger<ConsolesController> logger,
            AuthService authService, PasswordManager passwordManager,
            DispatcherFactory dispatcherFactory,
            ConsoleStateService consoleStateService,
            JwtTokenService jwtTokenService,
            IInterviewService interviewService,
            DomainProvider domainProvider,
            IEventService eventService,
            SurveyService surveyService,
            ICompanyQueries companyQueries,
            IInterviewListService interviewListService,
            InterviewingSettingsProvider interviewingSettingsProvider, 
            IPersonService personService,
            IPerformanceMetricsService performanceMetricsService,
            ActivityLoggerHelper activityLoggerHelper) : base(authService, dispatcherFactory)
        {
            _logger = logger;
            _passwordManager = passwordManager;
            _consoleStateService = consoleStateService;
            _jwtTokenService = jwtTokenService;
            _interviewService = interviewService;
            _domainProvider = domainProvider;
            _eventService = eventService;
            _surveyService = surveyService;
            _companyQueries = companyQueries;
            _interviewListService = interviewListService;
            _interviewingSettingsProvider = interviewingSettingsProvider;
            _personService = personService;
            _performanceMetricsService = performanceMetricsService;
            _activityLoggerHelper = activityLoggerHelper;
        }

        [Route("consoles/auth")]
        [HttpPost]
        [SwaggerResponse(200, "Ok, returns auth JWT token.")]
        [SwaggerResponse(403, "Unauthorized, user credentials are incorrect.")]
        [SwaggerResponse(400, "Bad request.")]
        public async Task<ActionResult<string>> LoginAsync(AuthData data)
        {
            if (data == null)
                return Unauthorized();

            var company = await _companyQueries.TryGetByAliasAsync(data.CompanyAlias);

            if (company == null)
            {
                _logger.LogWarning($"Failed login attempt occured. Company alias '{data.CompanyAlias}' not recognised for user '{data.Login}'.");
                return Unauthorized();
            }

            var person = await _authService.AuthAsync(company, data.Login, data.Password);

            if (person == null)
                return Unauthorized();

            using (_logger.BeginScope(LoggingFieldsProvider.GetAuthLoggingFields(company, person)))
            {
                var validatePersonResult = await _authService.ValidatePerson(person);

                var stationId = _authService.ValidateStationId(data.StationId);
                if (stationId != data.StationId)
                {
                    _logger.LogWarning(
                        $"Station id provided by user is not of a valid format. Station id given: '{data.StationId}'.");
                }

                if (validatePersonResult != ValidatePersonMessage.Success)
                    return MessagesToResponseConverter.ToResponse(validatePersonResult);

                var dispatcher = _dispatcherFactory.Create(person.CompanyId, person.Id);

                var domain = _domainProvider.GetCommonDomain();

                var token = _jwtTokenService.GenerateJwtToken(person);

                var settings = await dispatcher.ConfigurationService.GetSettings(dispatcher.CompanyId);
                
                try
                {
                    await dispatcher.RaiseEventAsync(new LoginEvent(person, domain, stationId, token, settings));
                }
                catch (DesktopConsoleConflictException)
                {
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.BbccDesktopLoginConflict
                    });
                }

                return Ok(token);
            }
        }

        [Route("consoles/terminate")]
        [HttpPost]
        [SwaggerResponse(200, "Ok, session is terminated.")]
        [SwaggerResponse(403, "Unauthorized, user credentials are incorrect.")]
        [SwaggerResponse(400, "Bad request.")]
        public async Task<ActionResult<string>> LogoutAsync(AuthData data)
        {
            if (data == null)
                return Unauthorized();

            var company = await _companyQueries.TryGetByAliasAsync(data.CompanyAlias);

            if (company == null)
            {
                _logger.LogWarning($"Failed logout attempt occured. Company alias '{data.CompanyAlias}' not recognised for user '{data.Login}'.");
                return Unauthorized();
            }

            var person = await _authService.AuthAsync(company, data.Login, data.Password);

            if (person == null)
                return Unauthorized();

            await _personService.TerminateSession(company.Id, person.Id);
            
            return new NoContentResult();
        }
        

        [Route("consoles/changepassword")]
        [HttpPost]
        [SwaggerResponse(204, "Ok, password was changed")]
        [SwaggerResponse(401, "Unauthorized, user credentials are incorrect.")]
        [SwaggerResponse(400, "Bad request.")]
        public async Task<ActionResult<string>> ChangePasswordAsync(ChangePasswordData data)
        {
            if (data == null)
                return Unauthorized();

            var company = await _companyQueries.TryGetByAliasAsync(data.CompanyAlias);
            if (company == null)
                return Unauthorized();

            var person = await _authService.AuthAsync(company, data.Login, data.Password);

            if (person == null || person.IsLocked)
                return Unauthorized();

            using (_logger.BeginScope(LoggingFieldsProvider.GetAuthLoggingFields(company, person)))
            {
                var result =
                    await _passwordManager.ChangePassword(person.CompanyId, person.Id, data.Password,
                        data.NewPassword);

                if (result == ValidateNewPasswordResult.Success && person.PasswordNeedsChange)
                {
                    await _personService.SetPasswordUpdated(company.Id, person.Id);
                }

                if (result == ValidateNewPasswordResult.Success)
                {
                    _activityLoggerHelper.LogActivityNow(
                        ActivityEventType.PasswordChanged,
                        ActivityEventNames.PasswordChanged,
                        company.Id,
                        person.Id,
                        new Dictionary<string, string>());
                }

                return MessagesToResponseConverter.ToResponse(result);
            }
        }

        [Route("consoles/current/intents/logout")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpPut]
        [SwaggerResponse(200, "Ok, intent was set.")]
        [LoggingScope]
        public async Task<IActionResult> SetPendingLogoutAsync()
        {
            await GetDispatcher().RaiseEventAsync(new UpdateLogoutIntentEvent(true));

            return Ok();
        }

        [Route("consoles/current/intents/logout")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpDelete]
        [SwaggerResponse(200, "Ok, intent was deleted.")]
        [LoggingScope]
        public async Task<IActionResult> DeletePendingLogoutAsync()
        {
            await GetDispatcher().RaiseEventAsync(new UpdateLogoutIntentEvent(false));

            return Ok();
        }

        [Route("consoles/current")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, returns console state")]
        [SwaggerResponse(401, "Unauthorized, if JWT token is incorrect or console/task entity doesn't exist")]
        [LoggingScope]
        public async Task<ActionResult<ConsoleData>> GetState()
        {
            HttpContext.Request.Headers.TryGetValue(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName, out var values);
            var token = values.FirstOrDefault();

            var state = await GetConsoleState();

            if (state == null || (token != null && state.JwtToken != token))
                return Unauthorized();

            return Ok(_consoleStateService.ConvertToDto(state));
        }

        [Route("consoles/current/command")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpPut]
        [SwaggerResponse(200, "Ok, operation is started")]
        [SwaggerResponse(409, "Conflict, operation is not started, because the operation doesn't match current state")]
        [LoggingScope]
        public async Task<IActionResult> ExecuteCommandAsync([FromQuery(Name = "type")] string type, [FromQuery(Name = "etag")] string etag)
        {
            var body = await new StreamReader(Request.Body).ReadToEndAsync();

            var command = new CommandFactory().Create(type, etag, body);

            await GetDispatcher().RaiseEventAsync(command);

            return command.Result ? Ok() : StatusCode((int)HttpStatusCode.Conflict);
        }

        [Route("consoles/current/redomenuitems")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, returns redo menu items")]
        [SwaggerResponse(400, "Bad request, current operation is not interviewing")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<InterviewHistoryEntry>>> GetRedoMenuItems()
        {
            var state = await GetConsoleState();
            if (state == null)
            {
                return Unauthorized();
            }

            if (!(state.ActiveOperation() is InterviewingOperationController.State operation))
                return new BadRequestObjectResult(new MessageData
                {
                    Message = MessageCode.OperationIsNotInterviewing
                });

            return Ok(await _interviewService.GetRedoMenuItems(state.Person.Id, operation.Survey.ProjectId,
                operation.Language.Id, operation.Interview.SID, operation.Interview.InterviewId,
                state.Domain, state.Person.CompanyId, state.Settings.EnforceCatiHostNameForSurveys));
        }

        [Route("consoles/current/events")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpPost]
        [SwaggerResponse(200, "Ok, events was processed")]
        [LoggingScope]
        public async Task<IActionResult> SaveEvents()
        {
            var state = await GetConsoleState();
            if (state == null)
            {
                return Unauthorized();
            }

            var (companyId, personId) = _authService.GetAuthInfoFromHttpContext(HttpContext);

            var body = await new StreamReader(Request.Body).ReadToEndAsync();

            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new EventInfoJsonConverter() },
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var events = JsonSerializer.Deserialize<EventsBatchData>(body, options);

            await _eventService.SaveEvents(companyId, personId, events);

            return NoContent();

        }

        [Route("consoles/current/surveyslist")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(201, "Ok, returns list of surveys available for interviewer")]
        [SwaggerResponse(400, "Bad request")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<SurveysListItem>>> GetSurveysList()
        {
            var state = await GetConsoleState();
            if (state == null)
            {
                return Unauthorized();
            }

            var capture = _activityLoggerHelper.StartCapture(
                ActivityEventType.SurveysListFetched,
                ActivityEventNames.SurveysListFetched,
                state.Person.CompanyId,
                state.Person.Id);

            var surveys = await _surveyService.GetSurveysListForInterviewer(state.Person.CompanyId, state.Person.Id);
            var surveysList = surveys.Select(SurveyService.ConvertFromSurveyToSurveysListItem).ToList();

            capture
                .WithDetail("SurveysCount", surveysList.Count.ToString())
                .Save();

            return Ok(surveysList);
        }

        [Route("consoles/current/surveys/{projectId}/interviewlist")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(201, "Ok, returns list of interviews available for interviewer in chosen survey")]
        [SwaggerResponse(400, "Bad request")]
        [LoggingScope]
        public async Task<ActionResult<InterviewList>> GetInterviewList([FromRoute] string projectId, [FromQuery] Dictionary<string, string> parameters)
        {
            var state = await GetConsoleState();
            if (state == null)
            {
                return Unauthorized();
            }
            
            var dispatcher = _dispatcherFactory.Create(state.Person.CompanyId, state.Person.Id);
            var survey = await dispatcher.SurveyService.GetAsync(state.Person.CompanyId, projectId);
            await dispatcher.RaiseEventAsync(new SelectManualSurveyEvent() {
                Survey = survey
            });
            
            var capture = _activityLoggerHelper.StartCapture(
                ActivityEventType.SurveyInterviewsListFetched,
                ActivityEventNames.SurveyInterviewsListFetched,
                state.Person.CompanyId,
                state.Person.Id,
                survey.Id,
                survey.ProjectId);

            var result = await _interviewListService.GetSurveyInterviews(
                state.Person.CompanyId, 
                projectId, 
                state.Person.Id,
                state.Person.AssignmentsListMode, 
                state.Person.DialType, 
                parameters);

            capture
                .WithDetail("InterviewsCount", result.InterviewsData.Count.ToString())
                .Save();

            return Ok(result);
        }

        [Route("consoles/current/companylogourl")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(201, "Ok, returns logo url for the company")]
        [SwaggerResponse(400, "Bad request")]
        [LoggingScope]
        public async Task<ActionResult<string>> GetCompanyLogoUrl()
        {
            var state = await GetConsoleState();
            if (state == null)
            {
                return Unauthorized();
            }

            return Ok(_interviewingSettingsProvider.GetCompanyLogoUrl(state.Person.CompanyId));
        }
        
        // Returns list of surveys that were worked on by interviewer in current call center day
        [Route("consoles/current/recentsurveys")]
        [Authorize(Policy = "CatiInterviewerPolicy")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, list of surveys.")]
        [LoggingScope]
        public async Task<ActionResult<List<SurveyDescription>>> GetSurveysWorkedOn()
        {
            var state = await GetConsoleState();

            if (state == null)
                return Unauthorized();

            var surveys =
                await _performanceMetricsService.GetSurveysWorkedOn(state.Person.CompanyId, state.Person.Id);

            var surveyFromState = state.ActiveOperation<InterviewingOperationController.State>()?.Survey;
            if (surveyFromState == null)
            {
                return Ok(surveys);
            }
            
            // If working on survey - make this survey first ir result
            surveys.RemoveAll(x => x.SurveyId == surveyFromState.Id);
            surveys.Insert(0, new SurveyDescription() {SurveyId = surveyFromState.Id, Description = surveyFromState.Name, Name = surveyFromState.ProjectId});
            return Ok(surveys);
        }
    }
}
