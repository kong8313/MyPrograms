using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IInterviewerConcurrencyReport
    {
        [Get("/reports/interviewerconcurrencyreport")]
        Task<HttpResponseMessage> BuildReport(string from, string to);
    }
}