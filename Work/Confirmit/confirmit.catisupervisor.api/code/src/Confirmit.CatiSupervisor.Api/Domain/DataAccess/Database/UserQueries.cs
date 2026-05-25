using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class UserQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public UserQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }
        public async Task<Dictionary<string, int>> GetUserIds(List<string> userNames)
        {
            using (var connection = _sqlConnectionProvider.AuthenticationConnection)
            {
                var query = "SELECT userid, username FROM [dbo].[user] WHERE username IN @UserNames";

                return (await connection.QueryAsync<(int userId, string userName)>(query, new { UserNames = userNames })).ToDictionary(x => x.userName, x => x.userId);
            }
        }

        public async Task<HashSet<int>> GetUsersWithCATIAdministrate()
        {
            using (var connection = _sqlConnectionProvider.AuthenticationConnection)
            {
                var query = @"SELECT userid
                            FROM [dbo].[user]
                            JOIN [dbo].[user_permission] ON user_id = userid
                            JOIN [dbo].[permission] ON id = permission_id
                            WHERE [dbo].[permission].[name] = @SystemCatiAdministrate 
                            OR [dbo].[permission].[name] = @SystemAdministrate";

                return (await connection.QueryAsync<int>(query, new { SystemCatiAdministrate = SystemPermissions.SystemCatiAdministrate, SystemAdministrate = SystemPermissions.SystemAdministrate })).ToHashSet();
            }
        }
    }
}