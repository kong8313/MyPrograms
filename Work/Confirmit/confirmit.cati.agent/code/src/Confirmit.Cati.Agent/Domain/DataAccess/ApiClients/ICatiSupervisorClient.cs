using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.Cati.Agent.Domain.DataAccess.ApiClients
{
    public interface ICatiSupervisorClient
    {
        [Put("/admin/companies/{id}")]
        Task<HttpResponseMessage> InitializeCompanyById([AliasAs("id")] int companyId);

        [Delete("/admin/companies/{id}")]
        Task<HttpResponseMessage> DeinitializeCompanyById([AliasAs("id")] int companyId);

        [Post("/supervisors/active/alert?companyId={id}")]
        Task<HttpResponseMessage> SendAlertNotification([AliasAs("id")] int companyId);
    }
}