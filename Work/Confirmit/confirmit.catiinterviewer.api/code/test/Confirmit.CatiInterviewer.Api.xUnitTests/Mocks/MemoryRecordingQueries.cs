using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CATI.Monitoring.Common.Contracts;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xUnitTests.Tools;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryRecordingQueries : IRecordingQueries
    {
        public TestContext _context;

        public List<PersonRecording> Records { get; set; } = new List<PersonRecording>();
        private int Id = 0;

        public MemoryRecordingQueries(TestContext context)
        {
            _context = context;
        }

        public Task<int> InsertRecordingRecord(int companyId, PersonRecording record)
        {
            record.Id = ++Id;
            Records.Add(record);
            return Task.FromResult(record.Id);
        }

        public Task<PersonRecordingInfo> TryGetRecordingInfo(int companyId, int recordingId)
        {
            var recording = Records.Single(x => x.Id == recordingId);
            return Task.FromResult(new PersonRecordingInfo
            {
                Id = recording.Id,
                SurveyId = recording.SurveyId,
                InterviewId = recording.InterviewId,
                PersonId = recording.PersonId,
                TimeStamp = recording.TimeStamp,
                HasEvents = recording.EventsFile?.Length > 0
            });
        }

        public Task<PersonRecordingInfo> TryGetRecordingInfoByCallId(int companyId, int callId)
        {
            var recording = Records.SingleOrDefault(x => x.CallId == callId);
            if (recording == null) return Task.FromResult((PersonRecordingInfo)null);

            return Task.FromResult(new PersonRecordingInfo
            {
                Id = recording.Id,
                SurveyId = recording.SurveyId,
                InterviewId = recording.InterviewId,
                PersonId = recording.PersonId,
                TimeStamp = recording.TimeStamp,
                HasEvents = recording.EventsFile?.Length > 0
            });
        }

        public Task ClearCallId(int companyId, int deferredMonitoringRecordId)
        {
            var recording = Records.Single(x => x.Id == deferredMonitoringRecordId);
            recording.CallId = null;
            return Task.CompletedTask;
        }

        public Task AppendRecordingEventsIfNeeded(int companyId, int recordingId, DateTime timestamp, byte[] package,
            bool completed, DateTime clientUtcTime, DateTime serverUtcTime)
        {
            var record = Records.Single(x => x.Id == recordingId);

            if (record.TimeStamp < timestamp)
            {
                record.EventsFile = record.EventsFile != null ? record.EventsFile.Concat(package).ToArray() : package;
                record.TimeStamp = timestamp;
                record.IsComplete = completed;
                record.ClientTimeUtc = clientUtcTime;
                record.ServerTimeUtc = serverUtcTime;
            }

            return Task.CompletedTask;
        }

        public Task UpdateRecordingExtendedStatus(int companyId, int recordingId, DateTime endUtcTime, int its)
        {
            var record = Records.Single(x => x.Id == recordingId);

            record.IsComplete = true;
            record.CallId = 0;
            record.TimeStamp = endUtcTime;
            record.IsRecording = false;

            return Task.CompletedTask;
        }

        public StateEventInfo[] GetEvents(string interviewTag)
        {
            var interview = _context.Interviews[interviewTag];

            var record = Records.Single(x => x.SurveyId == interview.Survey.SurveyId && x.InterviewId == interview.Id);

            return StateEventInfoDepacker.GetAllEvents(record.EventsFile).ToArray();
        }
    }
}