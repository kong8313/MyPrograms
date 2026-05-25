using Refit;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ISupervisors
    {
        [Post("/supervisors/{supervisorName}/active")]
        Task<IApiResponse> AddActiveSupervisor(string supervisorName, int companyId);

        [Delete("/supervisors/{supervisorName}/active")]
        Task<IApiResponse> RemoveActiveSupervisor(string supervisorName, int companyId);

        [Post("/supervisors/active/alert")]
        Task<IApiResponse> TriggerAlertForSupervisors(int companyId);
    }
}
