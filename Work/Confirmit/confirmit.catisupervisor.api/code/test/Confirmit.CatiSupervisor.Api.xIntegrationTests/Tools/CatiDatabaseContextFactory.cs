using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;

public static class CatiDatabaseContextFactory
{
    public static CatiDatabaseContext Create(int companyId)
    {
        var sqlConnectionProvider = new SqlConnectionProvider();

        var optionsBuilder = new DbContextOptionsBuilder<CatiDatabaseContext>();
        optionsBuilder.UseSqlServer(sqlConnectionProvider.GetConnectionForSpecificCompany(companyId));
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        
        var context = new CatiDatabaseContext(optionsBuilder.Options);

        return context;
    }
}