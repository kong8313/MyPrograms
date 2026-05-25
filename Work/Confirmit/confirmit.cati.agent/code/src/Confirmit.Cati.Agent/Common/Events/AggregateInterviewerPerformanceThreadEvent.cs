using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class AggregateInterviewerPerformanceThreadEvent : ManagementActivityEvent<NoManagementParameters>
{
    public AggregateInterviewerPerformanceThreadEvent(int companyId) : base(ManagementEventCategory.BackgroundTasks)
    {
        CompanyId = companyId;
    }
}