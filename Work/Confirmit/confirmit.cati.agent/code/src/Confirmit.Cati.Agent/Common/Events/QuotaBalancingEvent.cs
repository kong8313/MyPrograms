using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class QuotaBalancingEvent : ManagementActivityEvent<QuotaBalancingEventParameters>
{
    public QuotaBalancingEvent(int companyId, int surveySid, string projectId) :
        base(ManagementEventCategory.BackgroundTasks)
    {
        CompanyId = companyId;
        SurveySid = surveySid;
        ProjectId = projectId;

        Details = new QuotaBalancingEventParameters();
    }
}