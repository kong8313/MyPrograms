using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class TimezoneQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        public TimezoneQueries(ISqlConnectionProvider sqlConnectionProvider) 
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task ActivateTimezone(int companyId, int timezomeId)
        {
            var query = "EXEC BvSpTimezone_Activate @TzID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var entity = await connection.ExecuteAsync(query,
                    new { TzID = timezomeId });
            }
        }

        public async Task<int> GetCallCenterTimezoneId(int companyId, int callCenterId)
        {
            var query = "SELECT LocalTimezoneId FROM [BvCallCenter] WHERE ID = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { CallCenterId = callCenterId });
            }
        }
    }
}
