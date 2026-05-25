using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class BreakTypesQueries
    {
        private readonly CatiDatabaseContext _databaseContext;

        public BreakTypesQueries(CatiDatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task<BvBreakType> GetByIdAsync(int breakTypeId)
        {
            return await _databaseContext.BvBreakType.FirstOrDefaultAsync(x => x.Id == breakTypeId);
        }

        public async Task<IEnumerable<BvBreakType>> GetAllBreakTypesAsync()
        {
            return await _databaseContext.BvBreakType.ToListAsync();
        }

        public async Task<BvBreakType> AddAsync(BvBreakType breakType)
        {
            await _databaseContext.BvBreakType.AddAsync(breakType);
            await _databaseContext.SaveChangesAsync();
            return breakType;
        }

        public async Task<bool> UpdateBreakTypeAsync(BvBreakType newBreakTypeData)
        {
            var breakTypeFromDB = await GetByIdAsync(newBreakTypeData.Id);
            if (breakTypeFromDB == null)
            {
                return false;
            }

            _databaseContext.Entry(breakTypeFromDB).CurrentValues.SetValues(newBreakTypeData);
            await _databaseContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int breakTypeId)
        {
            var breakType = await GetByIdAsync(breakTypeId);
            if (breakType == null)
            {
                return false;
            }

            _databaseContext.BvBreakType.Remove(breakType);
            await _databaseContext.SaveChangesAsync();
            return true;
        }
    }
}
