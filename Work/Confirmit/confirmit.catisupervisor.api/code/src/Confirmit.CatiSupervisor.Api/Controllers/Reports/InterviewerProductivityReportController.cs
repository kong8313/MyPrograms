using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;

namespace Confirmit.CatiSupervisor.Api.Controllers.Reports;

[Authorize(Policy = AuthorizePolicies.AccessReportsPolicy)]
[Produces("application/json")]
public class InterviewerProductivityReportController : ControllerBase
{
    private readonly InterviewerProductivityReportService _interviewerProductivityReportService;
    private readonly InterviewerProductivityExcelReportService _interviewerProductivityExcelReportService;
    private readonly IEdmModel _edmModel;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly FileResponseProvider _fileResponseProvider;
    private readonly SurveyService _surveyService;

    public InterviewerProductivityReportController(InterviewerProductivityReportService interviewerProductivityReportService,
        IEdmModel edmModel, IUserInfoProvider userInfoProvider,
        InterviewerProductivityExcelReportService interviewerProductivityExcelReportService, FileResponseProvider fileResponseProvider, SurveyService surveyService)
    {
        _interviewerProductivityReportService = interviewerProductivityReportService;
        _edmModel = edmModel;
        _userInfoProvider = userInfoProvider;
        _interviewerProductivityExcelReportService = interviewerProductivityExcelReportService;
        _fileResponseProvider = fileResponseProvider;
        _surveyService = surveyService;
    }

    [HttpPost("/reports/interviewerproductivity/activesurveys")]
    public async Task<ActionResult<IEnumerable<SurveyInfo>>> GetActiveSurveys(
        [FromBody] InterviewerProductivityReportParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        var userName = _userInfoProvider.UserName;
        var surveys = await _interviewerProductivityReportService.GetActiveSurveys(companyId, userName, parameters);
        return Ok(surveys);
    }
    
    [HttpPost("/reports/interviewerproductivity")]
    public async Task<ActionResult<InterviewerProductivityReport>> BuildReport(
        [FromQuery(Name = "$top")] int top,
        [FromQuery(Name = "$skip")] int skip,
        [FromQuery(Name = "$orderby")] string orderby,
        [FromQuery(Name = "$filter")] string filter,
        [FromBody] InterviewerProductivityReportParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        var userName = _userInfoProvider.UserName;
        var report = await _interviewerProductivityReportService.GetReport(companyId, userName, parameters);
        report.Items = report.Items.AsQueryable().ApplyQuery(Request, _edmModel).Items;
        return Ok(report);
    }

    [HttpPost("/reports/interviewerproductivity/excel")]
    public async Task<IActionResult> BuildExcelReport([FromBody] InterviewerProductivityReportParameters parameters, CancellationToken cancellationToken)
    {
        var companyId = _userInfoProvider.CompanyId;
        var userName = _userInfoProvider.UserName;

        var fileStream = await GetExcelReport(companyId, userName, parameters, cancellationToken);
        return await _fileResponseProvider.GetExcelFileResponse(companyId, fileStream, "InterviewerProductivityReport");
    }

    public async Task<Stream> GetExcelReport(int companyId, string userName, InterviewerProductivityReportParameters parameters, CancellationToken cancellationToken)
    {
        var reports = new List<InterviewerProductivityReportExcelData>();

        var template = await _interviewerProductivityReportService.GetReportTemplate(parameters.TemplateId);
        if (template.SplitBySurvey)
        {
            var surveys = await _surveyService.GetBaseSurveyDataList(parameters.SurveyIds);
            foreach (var survey in surveys)
            {
                parameters.SurveyIds = [survey.ProjectId];
                var report = await _interviewerProductivityReportService.GetReport(companyId, userName, parameters);
                reports.Add(new InterviewerProductivityReportExcelData(report, survey.ProjectId, survey.Name));
            }
        }
        else
        {
            var report = await _interviewerProductivityReportService.GetReport(companyId, userName, parameters);
            reports.Add(new InterviewerProductivityReportExcelData(report));
        }

        var fileStream = await _interviewerProductivityExcelReportService.CreateExcelFileForReport(companyId, parameters, reports.ToArray(), cancellationToken);
        return fileStream;
    }
}