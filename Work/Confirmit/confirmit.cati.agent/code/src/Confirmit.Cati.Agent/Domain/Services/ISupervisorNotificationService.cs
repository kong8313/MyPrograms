using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public interface ISupervisorNotificationService
    {
        Task SendAlertsNotification(int companyId);
    }
}
