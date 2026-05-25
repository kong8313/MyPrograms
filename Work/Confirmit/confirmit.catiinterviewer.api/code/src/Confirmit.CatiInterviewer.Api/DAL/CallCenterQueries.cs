using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class CallCenterQueries : ICallCenterQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CallCenterQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }


        public async Task<CallCenterInfo> GetAsync(int companyId, int callCenterId)
        {
            CallCenterInfo callCenter;
            var callCenterQuery = "SELECT Id, Name, DialerId, LocalTimezoneId FROM BvCallCenter WHERE Id = @Id";
            var dialerIdQuery = "SELECT DialerId FROM BvDialerToCallCenter WHERE CallCenterId = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                callCenter = await connection.QuerySingleOrDefaultAsync<CallCenterInfo>(callCenterQuery, new { Id = callCenterId });
                var dialerIds = (await connection.QueryAsync<int>(dialerIdQuery, new { CallCenterId = callCenterId })).ToArray();
                callCenter.DialerIds = dialerIds;
            }

            return callCenter;
        }
    }
}
