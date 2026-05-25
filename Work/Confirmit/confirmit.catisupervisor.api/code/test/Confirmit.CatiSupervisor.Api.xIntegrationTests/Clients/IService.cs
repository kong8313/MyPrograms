using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Refit;

using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IService
    {
        [Get("/service/interviewerproductivityreport/templates/system")]
        Task<ApiResponse<InterviewerProductivityReportTemplate>> GetSystemTemplate();
        
        [Get("/service/interviewerproductivityreport/templates/{id}")]
        Task<ApiResponse<InterviewerProductivityReportTemplate>> GetTemplateById(int id, int companyId);

        [Get("/service/interviewerproductivityreport/templates/system")]
        Task<ApiResponse<InterviewerProductivityReportTemplate>> GetSystemTemplate(int companyId);

        [Post("/service/blacklist")]
        Task<HttpResponseMessage> AddNumberToBlackList(int companyId, string telephoneNumber, string projectId, int respondentId);

        [Get("/service/interviews")]
        Task<ApiResponse<CatiInterview[]>> GetInterviews(
            int companyId, int interviewerId, string telephoneNumber, 
            string respondentName, string filter, [Query(CollectionFormat.Multi)] string[] surveyList);
        
        [Put("/service/quotacellsstate")]
        Task<ApiResponse<HttpResponseMessage>> UpdateQuotaCellsState(
            int companyId, string projectId, [Body(BodySerializationMethod.Serialized)]List<QuotaCellsCountersStates> quotasCellsCountersStates);
    }
}