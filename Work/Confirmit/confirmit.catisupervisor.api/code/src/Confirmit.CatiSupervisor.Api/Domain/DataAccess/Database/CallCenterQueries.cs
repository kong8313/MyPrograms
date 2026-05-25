using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class CallCenterQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CallCenterQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int[]> GetDialerIdsForCallCenter(int companyId, int callCenterId)
        {
            var query = @"SELECT DialerId
                        FROM [BvDialerToCallCenter]
                        WHERE CallCenterId = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<int>(query, new { CallCenterId = callCenterId })).ToArray();
            }
        }
    }
}
