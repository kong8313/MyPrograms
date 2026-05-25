using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyOverviewReport
{
    [Post("/reports/surveyoverview")]
    Task<ApiResponse<SurveyOverviewReport>> BuildReport(
        [AliasAs("$top")] int top,
        [AliasAs("$skip")] int skip,
        [AliasAs("$orderby")] string orderby,
        [AliasAs("$filter")] string filter,
        [Body] SurveyOverviewReportParameters parameters);

    [Post("/reports/surveyoverview/excel")]
    Task<HttpResponseMessage> BuildExcelReport(
        [Body] SurveyOverviewExcelReportParameters parameters);
}