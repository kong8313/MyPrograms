using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IInterviewerProductivityReportTemplate
    {
        [Get("/interviewerproductivityreport/templates")]
        Task<IEnumerable<InterviewerProductivityReportTemplate>> GetList();

        [Get("/interviewerproductivityreport/templates/{id}")]
        Task<InterviewerProductivityReportTemplate> Get(int id);

        [Put("/interviewerproductivityreport/templates/{id}")]
        Task<HttpResponseMessage> Update(int id, InterviewerProductivityReportTemplate template);

        [Delete("/interviewerproductivityreport/templates/{id}")]
        Task<HttpResponseMessage> Delete(int id);

        [Post("/interviewerproductivityreport/templates")]
        Task<HttpResponseMessage> Create(InterviewerProductivityReportTemplate template);

        [Put("/interviewerproductivityreport/templates/{id}/default")]
        Task<HttpResponseMessage> SetAsDefault(int id);


    }
}