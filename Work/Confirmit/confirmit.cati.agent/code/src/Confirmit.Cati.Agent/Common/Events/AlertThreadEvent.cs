using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class AlertThreadEvent : ManagementActivityEvent<NoManagementParameters>
{
    public AlertThreadEvent(int companyId) : base(ManagementEventCategory.BackgroundTasks)
    {
        CompanyId = companyId;
    }
}