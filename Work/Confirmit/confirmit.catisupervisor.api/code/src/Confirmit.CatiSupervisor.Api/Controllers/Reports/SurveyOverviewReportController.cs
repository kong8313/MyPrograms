using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyOverview;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;

namespace Confirmit.CatiSupervisor.Api.Controllers.Reports;

[Authorize(Policy = AuthorizePolicies.AccessReportsPolicy)]
[Produces("application/json")]
public class SurveyOverviewReportController : ControllerBase
{
    private readonly SurveyOverviewReportService _surveyOverviewReportService;
    private readonly IEdmModel _edmModel;
    private readonly FileResponseProvider _fileResponseProvider;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SurveyOverviewExcelReportService _surveyOverviewExcelReportService;

    public SurveyOverviewReportController(SurveyOverviewReportService surveyOverviewReportService, IEdmModel edmModel, IUserInfoProvider userInfoProvider,
        SurveyOverviewExcelReportService surveyOverviewExcelReportService, FileResponseProvider fileResponseProvider)
    {
        _surveyOverviewReportService = surveyOverviewReportService;
        _edmModel = edmModel;
        _userInfoProvider = userInfoProvider;
        _surveyOverviewExcelReportService = surveyOverviewExcelReportService;
        _fileResponseProvider = fileResponseProvider;
    }


    [HttpPost("/reports/surveyoverview")]
    public async Task<ActionResult<SurveyOverviewReport>> BuildReport(
        [FromQuery(Name = "$top")] int top,
        [FromQuery(Name = "$skip")] int skip,
        [FromQuery(Name = "$orderby")] string orderby,
        [FromQuery(Name = "$filter")] string filter,
        [FromBody] SurveyOverviewReportParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        var report = await _surveyOverviewReportService.GetReport(companyId, parameters);
        report.Items = report.Items.AsQueryable().ApplyQuery(Request, _edmModel).Items;
        return Ok(report);
    }

    [HttpPost("/reports/surveyoverview/excel")]
    public async Task<IActionResult> BuildExcelReport([FromBody] SurveyOverviewExcelReportParameters parameters, CancellationToken cancellationToken)
    {
        var companyId = _userInfoProvider.CompanyId;
        var report = await _surveyOverviewReportService.GetReport(companyId, parameters);
        var fileStream = await _surveyOverviewExcelReportService.CreateExcelFileForReport(companyId, parameters, report, cancellationToken);

        return await _fileResponseProvider.GetExcelFileResponse(companyId, fileStream, "SurveyOverviewReport");
    }
}