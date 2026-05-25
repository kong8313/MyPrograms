using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class HubSynchronizationEvent: ManagementActivityEvent<NoManagementParameters>
{
    public HubSynchronizationEvent(int companyId) : base(ManagementEventCategory.BackgroundTasks)
    {
        CompanyId = companyId;
    }
}