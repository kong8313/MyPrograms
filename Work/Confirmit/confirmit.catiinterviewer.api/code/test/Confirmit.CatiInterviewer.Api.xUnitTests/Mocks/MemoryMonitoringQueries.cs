using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryMonitoringQueries : IMonitoringQueries
    {
        public List<PersonMonitoring> MonitoringRecords = new List<PersonMonitoring>();
        public Task<PersonMonitoring> GetMonitoringRecord(int companyId, int personId)
        {
            return Task.FromResult(MonitoringRecords.FirstOrDefault(x => x.PersonId == personId));
        }

        public Task InsertMonitoringEventRecord(int companyId, int personId, long monitoringSessionId, DateTime timeStamp,
            byte[] eventObject)
        {
            return Task.CompletedTask;
        }

        public Task SetTelephoneNumber(int companyId, string supervisorName, string telephoneNumber)
        {
            throw new NotImplementedException();
        }

        public Task UpdateIsLiveMonitoringEnabled(int companyId, long monitoringSessionId, bool isLiveMonitoringEnabled)
        {
            return Task.CompletedTask;
        }
    }
}
