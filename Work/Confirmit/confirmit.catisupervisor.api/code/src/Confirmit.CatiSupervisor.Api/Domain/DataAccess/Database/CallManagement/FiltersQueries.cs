using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;

public class FiltersQueries
{
    private readonly CatiDatabaseContext _catiDatabaseContext;
    private readonly ISqlConnectionProvider _connectionProvider;
    private readonly SidQueries _sidQueries;

    public FiltersQueries(CatiDatabaseContext catiDatabaseContext, ISqlConnectionProvider connectionProvider, SidQueries sidQueries)
    {
        _catiDatabaseContext = catiDatabaseContext;
        _connectionProvider = connectionProvider;
        _sidQueries = sidQueries;
    }

    public async Task<List<BvFilters>> GetFilters(int companyId, int surveyId, bool includeSiteWide)
    {
        return await _catiDatabaseContext.BvFilters.Where(x => (x.SurveySid == surveyId || includeSiteWide && x.SurveySid == 0) && x.Hidden != 1)
            .ToListAsync();
    }

    public async Task<BvFilters> GetById(int filterId)
    {
        return await _catiDatabaseContext.BvFilters.Where(x => x.Sid == filterId).SingleOrDefaultAsync();
    }

    public async Task<int> Add(BvFilters filter)
    {
        filter.Sid = await _sidQueries.GetNewSid();
        await _catiDatabaseContext.BvFilters.AddAsync(filter);
        await _catiDatabaseContext.SaveChangesAsync();
        return filter.Sid;
    }
}