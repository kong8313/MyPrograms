using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events
{
    public class AlertNotificationThreadEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public AlertNotificationThreadEvent(int companyId) : base(ManagementEventCategory.BackgroundTasks)
        {
            CompanyId = companyId;
        }
    }
}
