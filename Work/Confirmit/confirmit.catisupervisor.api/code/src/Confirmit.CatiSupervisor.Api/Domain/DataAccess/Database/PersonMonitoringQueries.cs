using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class PersonMonitoringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public PersonMonitoringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<BvPersonMonitoring> GetRecord(int companyId, int interviewerId, string supervisorName)
        {
            const string query = "SELECT [PersonSID], [supervisorName], [MonitoringSessionID], [TelephoneNumber] " +
                                 "FROM dbo.[BvPersonMonitoring] WHERE PersonSID = @PersonSID AND SupervisorName = @SupervisorName";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<BvPersonMonitoring>(query,
                    new
                    {
                        PersonSID = interviewerId,
                        SupervisorName = supervisorName,
                    });
            }
        }

        public async Task SetTelephoneNumber(int companyId, string supervisorName, string telephoneNumber)
        {
            const string query = "UPDATE dbo.[BvPersonMonitoring] SET TelephoneNumber = @TelephoneNumber WHERE SupervisorName = @SupervisorName";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query,
                    new
                    {
                        TelephoneNumber = telephoneNumber,
                        SupervisorName = supervisorName,
                    });
            }
        }
        
        public async Task SetLiveMonitoringState(int companyId, int interviewerId, bool isLiveMonitoringEnabled)
        {
            const string query = "UPDATE dbo.[BvPersonMonitoring] SET IsLiveMonitoringEnabled = @IsLiveMonitoringEnabled WHERE PersonSID = @PersonSID";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query,
                new
                {
                    IsLiveMonitoringEnabled = isLiveMonitoringEnabled,
                    PersonSID = interviewerId,
                });
        }
        
    }
}
