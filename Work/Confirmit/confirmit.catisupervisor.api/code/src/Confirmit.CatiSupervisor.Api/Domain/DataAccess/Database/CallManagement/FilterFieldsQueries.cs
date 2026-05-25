using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;

public class FilterFieldsQueries
{
    private readonly CatiDatabaseContext _catiDatabaseContext;
    private readonly ISqlConnectionProvider _connectionProvider;

    public FilterFieldsQueries(CatiDatabaseContext catiDatabaseContext, ISqlConnectionProvider connectionProvider)
    {
        _catiDatabaseContext = catiDatabaseContext;
        _connectionProvider = connectionProvider;
    }

    public async Task<List<BvFilterFields>> GetFilterFields(int filterId)
    {
        return await _catiDatabaseContext.BvFilterFields.Where(x => x.FilterSid == filterId).ToListAsync();
    }

    public async Task<List<BvFilterFields>> GetFilterFieldsByFilterIds(List<int> filterIds)
    {
        if (filterIds.Count == 0)
            return new List<BvFilterFields>();

        return await _catiDatabaseContext.BvFilterFields.Where(x => filterIds.Contains(x.FilterSid)).ToListAsync();
    }

    public async Task AddFields(List<BvFilterFields> filterField)
    {
        await _catiDatabaseContext.BvFilterFields.AddRangeAsync(filterField);
        await _catiDatabaseContext.SaveChangesAsync();
    }
}
