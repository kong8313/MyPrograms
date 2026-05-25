using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class CallHistoryCustomFieldsQueries
{
    private readonly CatiDatabaseContext _context;

    public CallHistoryCustomFieldsQueries(CatiDatabaseContext context)
    {
        _context = context;
    }

    public async Task<List<BvHistoryCustomFields>> GetCustomHistoryFields()
    {
        return await _context.BvHistoryCustomFields.ToListAsync();
    }

    public async Task SetCustomHistoryFields(List<BvHistoryCustomFields> fields)
    {
        await _context.BvHistoryCustomFields.ExecuteDeleteAsync();
        await _context.BvHistoryCustomFields.AddRangeAsync(fields);
        await _context.SaveChangesAsync();
    }
}