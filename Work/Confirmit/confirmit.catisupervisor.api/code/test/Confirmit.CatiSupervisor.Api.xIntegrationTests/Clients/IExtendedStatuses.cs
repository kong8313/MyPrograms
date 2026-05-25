using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IExtendedStatuses
    {
        [Get("/extendedstatusesgroup")]
        Task<IEnumerable<StateGroup>> GetStatusGroups();
        
        [Get("/extendedstatusesgroup/default")]
        Task<StateGroup> GetStatusGroup();

        [Get("/extendedstatusesgroup/{groupId}")]
        Task<StateGroup> GetStatusGroup(int groupId);

        [Get("/extendedstatusesgroup/default/statuses")]
        Task<IEnumerable<State>> GetStatusesForDefaultGroup();

        [Get("/extendedstatusesgroup/{groupId}/statuses")]
        Task<IEnumerable<State>> GetStatusesByGroupId(int groupId);

        [Get("/extendedstatusesgroup/default/statuses/{stateId}")]
        Task<State> GetStatusForDefaultGroupByStateId(int stateId);

        [Get("/extendedstatusesgroup/{groupId}/statuses/{stateId}")]
        Task<State> GetStatusByGroupIdAndStateId(int groupId, int stateId);
    }    
}