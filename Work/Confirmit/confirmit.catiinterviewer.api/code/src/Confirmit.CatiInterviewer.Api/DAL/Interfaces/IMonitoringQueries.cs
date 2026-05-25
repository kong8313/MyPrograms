using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IMonitoringQueries
    {
        Task<PersonMonitoring> GetMonitoringRecord(int companyId, int personId);
        Task InsertMonitoringEventRecord(int companyId, int personId, long monitoringSessionId, DateTime timeStamp, byte[] eventObject);
        Task UpdateIsLiveMonitoringEnabled(int companyId, long monitoringSessionId, bool isLiveMonitoringEnabled);
    }
}