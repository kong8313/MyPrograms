using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class MonitoringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public MonitoringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        internal async Task<BvSpPersonMonitoring_StartEntity> StartMonitoring(int companyId, int interviewerId, string supervisorName, long monitoringSessionId, string telephoneNumber, bool isLiveMonitoringEnabled = false)
        {
            const string query = "EXEC BvSpPersonMonitoring_Start @InterviewerId, @SupervisorName, @MonitoringSessionId, @TelephoneNumber, @IsWebMonitoring, @IsLiveMonitoringEnabled";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var entity = await connection.QueryAsync<BvSpPersonMonitoring_StartEntity>(query,
                    new
                    {
                        InterviewerId = interviewerId,
                        SupervisorName = supervisorName,
                        MonitoringSessionId = monitoringSessionId,
                        TelephoneNumber = telephoneNumber,
                        IsWebMonitoring = true,
                        IsLiveMonitoringEnabled = isLiveMonitoringEnabled
                    });

                return entity.FirstOrDefault();
            }
        }

        internal async Task StopMonitoring(int companyId, int interviewerId, string monitoringSessionId)
        {
            const string query = "EXEC BvSpPersonMonitoring_Stop @InterviewerId, @MonitoringSessionId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var entity = await connection.ExecuteAsync(query,
                    new
                    {
                        InterviewerId = interviewerId,
                        MonitoringSessionId = monitoringSessionId,
                    });
            }
        }

        internal async Task<IEnumerable<MonitoringInfo>> GetMonitorings(int companyId, string supervisorName)
        {
            var query = "SELECT PersonSID as PersonId, supervisorName as SupervisorName, " +
                "MonitoringSessionID as MonitoringSessionId, TelephoneNumber as TelephoneNumber " +
                "FROM BvPersonMonitoring " +
                "WHERE supervisorName=@SupervisorName";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<MonitoringInfo>(query, new { SupervisorName = supervisorName });
            }
        }

        internal async Task<List<BvPersonMonitoringEvents>> GetEvents(int companyId, int interviewerId, string monitoringSessionId, long lastSentId)
        {
            const string query = "EXEC BvSpPersonMonitoring_GetNewEvents @InterviewerId, @MonitoringSessionId, @LastSentId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var result = await connection.QueryAsync<BvPersonMonitoringEvents>(query,
                    new
                    {
                        InterviewerId = interviewerId,
                        MonitoringSessionId = monitoringSessionId,
                        LastSentId = lastSentId
                    });

                return result.ToList();
            }
        }

        internal async Task<long?> GetLastId(int companyId, int interviewerId, string monitoringSessionId)
        {
            const string query = "EXEC BvSpPersonMonitoring_GetLastID @InterviewerId, @MonitoringSessionId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var result = await connection.QueryAsync<BvSpPersonMonitoring_GetLastIDEntity>(query,
                    new
                    {
                        InterviewerId = interviewerId,
                        MonitoringSessionId = monitoringSessionId,
                    });

                var entity = result.FirstOrDefault();

                if ((entity == null) || !entity.LastSentID.HasValue)
                {
                    return null;
                }

                return entity.LastSentID.Value;
            }
        }

        internal async Task SetLastId(int companyId, int interviewerId, string monitoringSessionId, long lastSentId)
        {
            const string query = "EXEC BvSpPersonMonitoring_SetLastID @InterviewerId, @MonitoringSessionId, @LastSentId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var entity = await connection.ExecuteAsync(query,
                    new
                    {
                        InterviewerId = interviewerId,
                        MonitoringSessionId = monitoringSessionId,
                        LastSentId = lastSentId
                    });
            }
        }

        internal async Task<BvSpPersonMonitoring_StartEntity> GetActiveMonitoring(int companyId, int interviewerId)
        {
            const string query = "EXEC BvSpPersonMonitoring_IsStart @InterviewerId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var entity = (await connection.QueryAsync<BvSpPersonMonitoring_StartEntity>(query,
                    new
                    {
                        InterviewerId = interviewerId,
                    })).FirstOrDefault();

                if (entity == null)
                {
                    throw new Exception($"BvSpPersonMonitoring_IsStart stored procedure did not return a row. /// interviewerId=[{interviewerId}]");
                }

                if (entity.Result == 0)
                {
                    return null;
                }

                return entity;
            }
        }
    }
}
