using Confirmit.Cati.Agent.Domain.DataAccess.ApiClients;
using Confirmit.NetCore.Identity.Sdk.Clients;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class SupervisorNotificationService : ISupervisorNotificationService
    {
        private readonly ICatiSupervisorClient _catiSupervisorClient;
        private readonly IConfirmitTrustedClient _client;
        
        public SupervisorNotificationService(
            ICatiSupervisorClient catiSupervisorClient,
            IConfirmitTrustedClient client)
        {
            _catiSupervisorClient = catiSupervisorClient;
            _client = client;
        }

        public async Task SendAlertsNotification(int companyId)
        {
            try
            {
                await _client.InvokeAsync(Constants.CatiSupervisorScopes, () => _catiSupervisorClient.SendAlertNotification(companyId))
                    .ConfigureAwait(false);
            }
            catch
            {
                //Ignore Error
            }
        }
    }
}
