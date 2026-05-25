using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface IExtendedStatusesQueries
    {
        Task<IEnumerable<State>> GetStatusesByGroupIdAsync(int groupId);
        Task<State> GetStatusByGroupIdAndStateIdAsync(int groupId, int stateId);
        Task<List<BvStateGroup>> SearchAsync(string searchText);
    }
}
