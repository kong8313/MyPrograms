using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class MonitoringQueries : IMonitoringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public MonitoringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<PersonMonitoring> GetMonitoringRecord(int companyId, int personId)
        {
            var query = @"SELECT [PersonSID] as PersonId, [supervisorName] as SupervisorName, [MonitoringSessionID] as SessionId, 
                          TelephoneNumber, IsWebMonitoring, IsLiveMonitoringEnabled
                          FROM [dbo].[BvPersonMonitoring] WHERE [PersonSID]=@PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<PersonMonitoring>(query, new
                {
                    PersonId = personId
                });
            }
        }
        
        public async Task InsertMonitoringEventRecord(int companyId, int personId, long monitoringSessionId, DateTime timeStamp, byte[] eventObject)
        {
            var query = @"EXEC BvSpPersonMonitoring_InsertEvent @PersonId, @MonitoringSessionId, @TimeStamp, 0, @EventObject";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                try
                {
                    await connection.ExecuteAsync(query, new
                    {
                        PersonId = personId,
                        MonitoringSessionId = monitoringSessionId,
                        TimeStamp = timeStamp,
                        EventObject = eventObject
                    });
                }
                catch (SqlException ex)
                {
                    // Ignore exceptions like 'The INSERT statement conflicted with the FOREIGN KEY constraint "FK_BvPersonMonitoringEvents_BvPersonMonitoring".'
                    if (ex.Number != Constants.ReferenceConstraintConflict)
                    {
                        throw;
                    }
                }
            }
        }

        public async Task UpdateIsLiveMonitoringEnabled(int companyId, long monitoringSessionId, bool isLiveMonitoringEnabled)
        {
            var query = @"UPDATE [dbo].[BvPersonMonitoring] SET 
                        [IsLiveMonitoringEnabled] = @IsLiveMonitoringEnabled 
                        WHERE MonitoringSessionID=@MonitoringSessionId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    MonitoringSessionId = monitoringSessionId,
                    IsLiveMonitoringEnabled = isLiveMonitoringEnabled
                });
            }
        }
    }
}