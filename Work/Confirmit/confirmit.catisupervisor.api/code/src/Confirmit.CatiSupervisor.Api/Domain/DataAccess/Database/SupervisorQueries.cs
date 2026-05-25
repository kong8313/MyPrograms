using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Threading.Tasks;
using Confirmit.DataServices.RDataAccess;
using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class SupervisorQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public SupervisorQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<List<ActiveSupervisorInfo>> GetActiveSupervisors(int companyId)
        {
            var query = @"SELECT UserName, CallCenterId, Name AS CallCenterName 
                        FROM [BvSupervisorsActive]
                        INNER JOIN [BvCallCenter] ON ID = CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<ActiveSupervisorInfo>(query)).ToList();
            }
        }

        public async Task AddActiveSupervisor(int companyId, string userName)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using (var transaction = await connection.BeginTransactionAsync())
            {
                var updateQuery = $@"
                    UPDATE BvSupervisorsActive WITH (UPDLOCK)
                    SET Connections = Connections + 1, LastActiveTime = GETUTCDATE()
                    WHERE UserName = @UserName";
                var rowsUpdated = await connection.ExecuteAsync(updateQuery, new { UserName = userName }, transaction);
                if (rowsUpdated == 0)
                {
                    // CallCenterId will be populated in other request
                    var insertQuery = $@"
                    INSERT INTO BvSupervisorsActive (UserName, LastActiveTime, Connections, CallCenterId) 
                    VALUES (@UserName, GETUTCDATE(), 1, 0)";
                    await connection.ExecuteAsync(insertQuery, new { UserName = userName }, transaction);
                }
                await transaction.CommitAsync();
            }
        }

        public async Task UpdateActiveSuperisorCallCenter(int companyId, string userName, int callCenterId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var updateQuery = $@"
                    UPDATE BvSupervisorsActive WITH (UPDLOCK)
                    SET CallCenterId = @CallCenterId, LastActiveTime = GETUTCDATE()
                    WHERE UserName = @UserName";
            await connection.ExecuteAsync(updateQuery, new { UserName = userName, CallCenterId = callCenterId });
        }

        public async Task RemoveActiveSupervisor(int companyId, string userName)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using (var transaction = await connection.BeginTransactionAsync())
            {
                var updateQuery = @"
                UPDATE BvSupervisorsActive WITH (UPDLOCK)
                SET Connections = Connections - 1
                OUTPUT inserted.Connections
                WHERE UserName = @UserName";
                var connections = await connection.ExecuteScalarAsync<int?>(updateQuery, new { UserName = userName }, transaction);

                if (connections == null) return;

                if (connections <= 0)
                {
                    var deleteQuery = $@"
                    DELETE FROM BvSupervisorsActive 
                    WHERE UserName = @UserName";
                    await connection.ExecuteAsync(deleteQuery, new { UserName = userName }, transaction);
                }
                await transaction.CommitAsync();
            }
        }
    }
}
