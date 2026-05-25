using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.Mocks
{
    public class MemoryAlertQueries : IAlertQueries
    {
        private Dictionary<string, DateTime> _lastAlertTriggerTime = new Dictionary<string, DateTime>();
        public Task<DateTime> GetAlertLastTriggerTimeByCallCenter(int companyId, string type, int callCenterId)
        {
            if (_lastAlertTriggerTime.TryGetValue(type, out var result))
            {
                return Task.FromResult(result);
            } else
            {
                return Task.FromResult(new DateTime(0));
            }
        }

        public Task UpdateAlertLastTriggerTime(int companyId, string alertType, int callCenterId)
        {
            _lastAlertTriggerTime.Add(alertType, DateTime.UtcNow);
            return Task.FromResult(0);
        }
    }
}
