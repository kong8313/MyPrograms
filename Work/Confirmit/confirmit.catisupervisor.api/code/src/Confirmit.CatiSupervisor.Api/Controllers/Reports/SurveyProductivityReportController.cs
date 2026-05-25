using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyProductivity;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;

namespace Confirmit.CatiSupervisor.Api.Controllers.Reports;

[Authorize(Policy = AuthorizePolicies.AccessReportsPolicy)]
[Produces("application/json")]
public class SurveyProductivityReportController : ControllerBase
{
    private readonly SurveyProductivityReportService _surveyProductivityReportService;
    private readonly SurveyProductivityExcelReportService _surveyProductivityExcelReportService;
    private readonly IEdmModel _edmModel;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly FileResponseProvider _fileResponseProvider;
    
    public SurveyProductivityReportController(SurveyProductivityReportService surveyProductivityReportService, IEdmModel edmModel,
        IUserInfoProvider userInfoProvider, FileResponseProvider fileResponseProvider, SurveyProductivityExcelReportService surveyProductivityExcelReportService)
    {
        _surveyProductivityReportService = surveyProductivityReportService;
        _edmModel = edmModel;
        _userInfoProvider = userInfoProvider;
        _fileResponseProvider = fileResponseProvider;
        _surveyProductivityExcelReportService = surveyProductivityExcelReportService;
    }
    
    [HttpPost("/reports/surveyproductivity/activesurveys")]
    public async Task<ActionResult<IEnumerable<SurveyInfo>>> GetActiveSurveys(
        [FromBody] SurveyProductivityActiveSurveysParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        var surveys = await _surveyProductivityReportService.GetActiveSurveys(companyId, parameters);
        return Ok(surveys);
    }


    [HttpPost("/reports/surveyproductivity")]
    public async Task<ActionResult<SurveyProductivityReport>> BuildReport(
        [FromQuery(Name = "$top")] int top,
        [FromQuery(Name = "$skip")] int skip,
        [FromQuery(Name = "$orderby")] string orderby,
        [FromQuery(Name = "$filter")] string filter,
        [FromBody] SurveyProductivityReportParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        var report = await _surveyProductivityReportService.GetReport(companyId, parameters);
        report.Items = report.Items.AsQueryable().ApplyQuery(Request, _edmModel).Items.ToList();
        return Ok(report);
    }

    [HttpPost("/reports/surveyproductivity/excel")]
    public async Task<ActionResult<SurveyProductivityReport>> BuildExcelReport(
        [FromBody] SurveyProductivityReportExcelParameters parameters)
    {
        if (parameters.SurveyIds == null || parameters.SurveyIds.Length == 0)
        {
            return BadRequest("no surveys specified");
        }

        var companyId = _userInfoProvider.CompanyId;

        var reports = new List<SurveyProductivityReport>();
        foreach (var surveyId in parameters.SurveyIds)
        {
            var singleSurveyParameters = new SurveyProductivityReportParameters() {
                SurveyId = surveyId,
                EndTime = parameters.EndTime,
                GroupIds = parameters.GroupIds,
                InterviewerIds = parameters.InterviewerIds,
                StartTime = parameters.StartTime,
                StatusCodes = parameters.StatusCodes,
                SurveyVariables = parameters.SurveyVariables,
                ShiftEndTime = parameters.ShiftEndTime,
                ShiftStartTime = parameters.ShiftStartTime,
                CallCenterIds = parameters.CallCenterIds
            };
            var report = await _surveyProductivityReportService.GetReport(companyId, singleSurveyParameters);
            reports.Add(report);
        }
        
        var fileStream = await _surveyProductivityExcelReportService.CreateExcelFileForReport(companyId, parameters, reports.ToArray(), CancellationToken.None);

        return await _fileResponseProvider.GetExcelFileResponse(companyId, fileStream, "SurveyProductivityeport");
    }
}