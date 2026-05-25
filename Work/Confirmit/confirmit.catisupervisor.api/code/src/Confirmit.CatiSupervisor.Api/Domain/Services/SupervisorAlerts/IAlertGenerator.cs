using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public interface IAlertGenerator
    {
        Task<List<SupervisorAlert>> GenerateAlertsByCallCenters(int companyId, List<int> callCenterIds);
    }
}
