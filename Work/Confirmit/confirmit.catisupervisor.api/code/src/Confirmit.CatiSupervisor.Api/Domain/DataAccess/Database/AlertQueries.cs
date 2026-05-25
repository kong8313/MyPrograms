using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class AlertQueries : IAlertQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public AlertQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<DateTime> GetAlertLastTriggerTimeByCallCenter(int companyId, string type, int callCenterId)
        {
            var query = "SELECT TriggerTime FROM BvAlerts WHERE Type = @AlertType AND CallCenterId = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QuerySingleOrDefaultAsync<DateTime>(query, new { AlertType = type, CallCenterId = callCenterId }));
            }
        }

        public async Task UpdateAlertLastTriggerTime(int companyId, string alertType, int callCenterId)
        {
            var updateQuery = "UPDATE BvAlerts SET TriggerTime = GETUTCDATE() WHERE Type = @AlertType AND CallCenterId = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var rowsUpdated = await connection.ExecuteAsync(updateQuery, new { AlertType = alertType, CallCenterId = callCenterId });
                if (rowsUpdated == 0)
                {
                    var insertQuery = $@"
                    INSERT INTO BvAlerts (Type, TriggerTime, CallCenterId) 
                    VALUES (@AlertType, GETUTCDATE(), @CallCenterId)";
                    await connection.ExecuteAsync(insertQuery, new { AlertType = alertType, CallCenterId = callCenterId });
                }
            }
        }
    }
}
