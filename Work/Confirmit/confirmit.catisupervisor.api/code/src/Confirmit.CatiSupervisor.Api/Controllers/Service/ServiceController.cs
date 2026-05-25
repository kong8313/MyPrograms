using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Route("service")]
    [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IProductivityReportTemplateService _productivityReportTemplateService;
        private readonly BlacklistService _blacklistService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly InterviewService _interviewService;
        private readonly SurveyService _surveyService;
        private readonly QuotaStateService _quotaStateService;
        
        public ServiceController(
            IProductivityReportTemplateService productivityReportTemplateService, 
            BlacklistService blacklistService,
            IUserInfoProvider userInfoProvider,
            InterviewService interviewService,
            SurveyService surveyService,
            QuotaStateService quotaStateService)
        {
            _productivityReportTemplateService = productivityReportTemplateService;
            _blacklistService = blacklistService;
            _userInfoProvider = userInfoProvider;
            _interviewService = interviewService;
            _surveyService = surveyService;
            _quotaStateService = quotaStateService;
        }

        [HttpGet("interviewerproductivityreport/templates/system")]
        public async Task<ActionResult<IEnumerable<InterviewerProductivityReportTemplate>>> GetSystemTemplate()
        {
            var template = await _productivityReportTemplateService.GetSystemTemplate();
            return Ok(template);
        }

        [HttpGet("interviewerproductivityreport/templates/{id}")]
        public async Task<ActionResult<IEnumerable<InterviewerProductivityReportTemplate>>> GetTemplate(int id)
        {
            var template = await _productivityReportTemplateService.GetTemplateWithoutCheck(id);
            return Ok(template);
        }
        
        [HttpPost("blacklist")]
        public async Task<ActionResult> AddNumberToBlackList([FromQuery] string telephoneNumber, [FromQuery]string projectId, [FromQuery]int respondentId)
        {
            await _blacklistService.AddNumber(_userInfoProvider.CompanyId, telephoneNumber, projectId, respondentId);
            return Ok();
        }

        [HttpGet("interviews")]
        public async Task<ActionResult<CatiInterview[]>> GetInterviews(
            [FromQuery] int interviewerId, [FromQuery] string telephoneNumber, 
            [FromQuery] string respondentName, [FromQuery] string filter, [FromQuery] string[] surveyList)
        {
            var result = await _interviewService.GetInterviews(_userInfoProvider.CompanyId, surveyList, telephoneNumber, respondentName, filter, interviewerId );

            return Ok(result);
        }
        
        [HttpPut("quotacellsstate")]
        public async Task<ActionResult> UpdateQuotaCellsState(
            [FromQuery] string projectId, [FromBody] List<QuotaCellsCountersStates> quotasCellsCountersStates)
        {
            var survey = await _surveyService.TryGet(projectId);
            
            foreach (var quotasCellsCountersState in quotasCellsCountersStates)
            {
                var evt = new QuotaCellsStateChangedEvent(
                    0, projectId, quotasCellsCountersState.QuotaId, quotasCellsCountersState.CellsCountersStates)
                {
                    ObjectId = survey.Sid
                };
                await _quotaStateService.OnQuotaCellsStateChanged(
                    _userInfoProvider.CompanyId, survey.Sid, quotasCellsCountersState.QuotaId, quotasCellsCountersState.CellsCountersStates);
                evt.Finish();
            }
            
            return Ok();
        }
    }
}
