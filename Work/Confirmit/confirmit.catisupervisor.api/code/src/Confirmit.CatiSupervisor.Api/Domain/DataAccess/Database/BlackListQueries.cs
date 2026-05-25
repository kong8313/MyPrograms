using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class BlackListQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CatiDatabaseContext _databaseContext;

        public BlackListQueries (CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task Insert(int companyId, string telephoneNUmber, string comment, int type = 1)
        {
            var query = "INSERT INTO BvTelephoneBlacklist ([TelephoneNumber], [Type], [Timestamp], [Comment]) VALUES (@TelephoneNumber, @Type, @Timestamp, @Comment)";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.QueryAsync(query, new { TelephoneNumber = telephoneNUmber, Type = type, Timestamp = DateTime.UtcNow, Comment = comment });
        }
    }
}
