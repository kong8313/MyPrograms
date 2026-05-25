using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class ExtendedStatusesQueries : IExtendedStatusesQueries
    {
        private readonly CatiDatabaseContext _context;

        public ExtendedStatusesQueries (CatiDatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<State>> GetStatusesByGroupIdAsync(int groupId)
        {
            return await _context.BvState.Where(x => x.StateGroupId == groupId).Select(x => new State(x)).ToListAsync();
        }

        public async Task<State> GetStatusByGroupIdAndStateIdAsync(int groupId, int stateId)
        {
            var bvState = await _context.BvState.FirstOrDefaultAsync(x => x.StateGroupId == groupId && x.StateId == stateId);
            return bvState != null ? new State(bvState) : null;
        }

        public async Task<List<BvStateGroup>> SearchAsync(string searchText)
        {
            return await _context.BvStateGroup
                .AsNoTracking()
                .Where(x => EF.Functions.Like(x.Name, "%" + searchText + "%", "\\"))
                .ToListAsync();
        }
    }

}
