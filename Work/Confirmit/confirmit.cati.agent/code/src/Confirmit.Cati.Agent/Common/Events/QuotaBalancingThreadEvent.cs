using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class QuotaBalancingThreadEvent : ManagementActivityEvent<NoManagementParameters>
{
    public QuotaBalancingThreadEvent() :
        base(ManagementEventCategory.BackgroundTasks)
    {
    }
}