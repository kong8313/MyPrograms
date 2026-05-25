using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

public class AppointmentAlertThreadEvent : ManagementActivityEvent<NoManagementParameters>
{
    public AppointmentAlertThreadEvent(int companyId) : base(ManagementEventCategory.BackgroundTasks)
    {
        CompanyId = companyId;
    }
}