using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyProductivityReport
{
    [Post("/reports/surveyproductivity/activesurveys")]
    Task<IEnumerable<SurveyInfo>> GetActiveSurveys(
        [Body] SurveyProductivityActiveSurveysParameters parameters);
    
    [Post("/reports/surveyproductivity")]
    Task<ApiResponse<SurveyProductivityReport>> BuildReport(
        [AliasAs("$top")] int top,
        [AliasAs("$skip")] int skip,
        [AliasAs("$orderby")] string orderby,
        [AliasAs("$filter")] string filter,
        [Body] SurveyProductivityReportParameters parameters);

    [Post("/reports/surveyproductivity/excel")]
    Task<HttpResponseMessage> BuildExcelReport(
        [Body] SurveyProductivityReportExcelParameters parameters);
}