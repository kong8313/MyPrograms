using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class ExtendedStatusesGroupQueries : IExtendedStatusesGroupQueries
    {
        private readonly CatiDatabaseContext _context;
        private readonly ILogger<ExtendedStatusesGroupQueries> _logger;

        public ExtendedStatusesGroupQueries(CatiDatabaseContext context, ILogger<ExtendedStatusesGroupQueries> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StateGroup> GetDefaultGroupAsync()
        {
            int minOrder = await _context.BvStateGroup.MinAsync(x => x.Order);
            var bvStateGroup = await _context.BvStateGroup.FirstOrDefaultAsync(x => x.Order == minOrder);
            return bvStateGroup != null ? new StateGroup(bvStateGroup) : null;
        }

        public async Task<StateGroup> GetGroupByIdAsync(int id)
        {
            var bvStateGroup = await _context.BvStateGroup.FirstOrDefaultAsync(x => x.Id == id);
            return bvStateGroup != null ? new StateGroup(bvStateGroup) : null;
        }

        public async Task<IEnumerable<StateGroup>> GetAllGroupsAsync()
        {
            var groups = await _context.BvStateGroup.ToListAsync();
            return System.Linq.Enumerable.Select(groups, x => new StateGroup(x));
        }
    }
}