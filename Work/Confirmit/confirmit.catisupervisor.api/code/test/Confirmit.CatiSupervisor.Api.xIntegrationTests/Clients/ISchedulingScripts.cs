using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ISchedulingScripts
    {
        [Get("/schedulingscripts/{scheduleId}/errors")]
        Task<IReadOnlyCollection<ScheduleError>> GetScheduleErrors(int scheduleId);

        [Get("/schedulingscripts/{scheduleId}")]
        Task<SchedulingScript> GetSchedule(int scheduleId);
        
        [Get("/schedulingscripts")]
        Task<IEnumerable<SchedulingScript>> GetAll();
    }
}
