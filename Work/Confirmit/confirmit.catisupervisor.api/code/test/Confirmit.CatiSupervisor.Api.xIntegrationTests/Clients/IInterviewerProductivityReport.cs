using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IInterviewerProductivityReport
{
    [Post("/reports/interviewerproductivity/activesurveys")]
    Task<IEnumerable<SurveyInfo>> GetActiveSurveys([Body] InterviewerProductivityReportParameters parameters);
    
    [Post("/reports/interviewerproductivity")]
    Task<ApiResponse<InterviewerProductivityReport>> BuildReport(
        [AliasAs("$top")] int top,
        [AliasAs("$skip")] int skip,
        [AliasAs("$orderby")] string orderby,
        [AliasAs("$filter")] string filter,
        [Body] InterviewerProductivityReportParameters parameters);
    
    [Post("/reports/interviewerproductivity/excel")]
    Task<HttpResponseMessage> BuildReport([Body] InterviewerProductivityReportParameters parameters);
}