using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface IExtendedStatusesGroupQueries
    {
        Task<StateGroup> GetDefaultGroupAsync();
        Task<StateGroup> GetGroupByIdAsync(int id);
        Task<IEnumerable<StateGroup>> GetAllGroupsAsync();
    }
}
