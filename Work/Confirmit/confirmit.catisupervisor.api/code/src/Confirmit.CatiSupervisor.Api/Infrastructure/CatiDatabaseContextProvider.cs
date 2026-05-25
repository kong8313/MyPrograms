using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class CatiDatabaseContextProvider
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public CatiDatabaseContextProvider(IUserInfoProvider userInfoProvider, ISqlConnectionProvider sqlConnectionProvider)
    {
        _userInfoProvider = userInfoProvider;
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public CatiDatabaseContext GetDbContext()
    {
        return GetDbContext(false);
    }

    public CatiDatabaseContext GetReadonlyDbContext()
    {
        return GetDbContext(true);
    }

    private CatiDatabaseContext GetDbContext(bool readOnly)
    {
        var companyId = _userInfoProvider.CompanyId;

        var optionsBuilder = new DbContextOptionsBuilder<CatiDatabaseContext>();

        SqlConnection connection;

        if (readOnly)
            connection = _sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(companyId, false);
        else
            connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId, false);

        optionsBuilder.UseSqlServer(connection);
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        
        var context = new CatiDatabaseContext(optionsBuilder.Options);

        return context;
    }
}