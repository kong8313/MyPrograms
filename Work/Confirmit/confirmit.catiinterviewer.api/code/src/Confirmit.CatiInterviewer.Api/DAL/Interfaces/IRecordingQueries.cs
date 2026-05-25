using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IRecordingQueries
    {
        Task<int> InsertRecordingRecord(int companyId, PersonRecording record);
        Task<PersonRecordingInfo> TryGetRecordingInfo(int companyId, int recordingId);
        Task<PersonRecordingInfo> TryGetRecordingInfoByCallId(int companyId, int callId);
        Task ClearCallId(int companyId, int deferredMonitoringRecordId);
        Task AppendRecordingEventsIfNeeded(int companyId, int recordingId, DateTime timestamp, byte[] package, bool completed, DateTime clientUtcTime, DateTime serverUtcTime);
        Task UpdateRecordingExtendedStatus(int companyId, int recordingId, DateTime endUtcTime, int its);
    }
}
