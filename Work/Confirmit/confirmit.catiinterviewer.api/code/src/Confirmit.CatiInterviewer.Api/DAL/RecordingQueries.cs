using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class RecordingQueries : IRecordingQueries
    {
        private const string SelectQuery = "SELECT [ID] as Id, [PersonSID] as PersonId, [InterviewID] as InterviewId, " +
                                           "[SurveySID] as SurveyId, [TimeStamp], " +
                                           "CASE WHEN LEN([EventsFile]) > 0 THEN 1 ELSE 0 END as HasEvents " +
                                           "FROM [dbo].[BvPersonDeferredMonitoring]";

        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public RecordingQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int> InsertRecordingRecord(int companyId, PersonRecording record)
        {
            var query =
                @"INSERT INTO[dbo].[BvPersonDeferredMonitoring]([PersonSID],[InterviewID],[SurveySID],[TimeStamp],[HasAudio],[RequestAudio],[EventsFile],[StartingFile],[IsRecording],
                                [IsComplete],[ClientTimeUtc],[ServerTimeUtc],[CallID],[CallCenterId],[RespondentName],[TelephoneNumber],[InterviewDuration],[RecordCreationTime])
                            VALUES(@PersonId,@InterviewId,@SurveyId,@TimeStamp,@HasAudio,@RequestAudio,@EventsFile,@StartingFile,@IsRecording,@IsComplete,@ClientTimeUtc,@ServerTimeUtc,@CallId,
                                @CallCenterId,@RespondentName,@TelephoneNumber,@InterviewDuration,@RecordCreationTime );
            SELECT SCOPE_IDENTITY();";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new {
                    PersonId = record.PersonId,
                    InterviewId = record.InterviewId,
                    SurveyId = record.SurveyId,
                    TimeStamp = record.TimeStamp,
                    HasAudio = record.HasAudio,
                    RequestAudio = record.RequestAudio,
                    EventsFile = record.EventsFile,
                    StartingFile = record.StartingFile,
                    IsRecording = record.IsRecording,
                    IsComplete = record.IsComplete,
                    ClientTimeUtc = record.ClientTimeUtc,
                    ServerTimeUtc = record.ServerTimeUtc,
                    CallId = record.CallId,
                    CallCenterId = record.CallCenterId,
                    RespondentName = record.RespondentName,
                    TelephoneNumber = record.TelephoneNumber,
                    InterviewDuration = record.InterviewDuration,
                    RecordCreationTime = record.RecordCreationTime
                });
            }
        }

        public async Task<PersonRecordingInfo> TryGetRecordingInfo(int companyId, int recordingId)
        {
            var query = SelectQuery + " WHERE ID=@RecordingId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<PersonRecordingInfo>(query, new { RecordingId = recordingId});
            }
        }
        public async Task<PersonRecordingInfo> TryGetRecordingInfoByCallId(int companyId, int callId)
        {
            var query = SelectQuery + " WITH (INDEX(IX_BvPersonDeferredMonitoring_CallID)) WHERE CallID=@CallId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<PersonRecordingInfo>(query, new { CallId = callId });
            }
        }

        public async Task ClearCallId(int companyId, int deferredMonitoringRecordId)
        {
            var query = @"UPDATE [dbo].[BvPersonDeferredMonitoring] SET [CallID] = NULL WHERE ID = @DeferredMonitoringRecordId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { DeferredMonitoringRecordId = deferredMonitoringRecordId});
            }
        }

        public async Task AppendRecordingEventsIfNeeded(int companyId, int recordingId,
            DateTime timestamp, byte[] package,
            bool completed, DateTime clientUtcTime, DateTime serverUtcTime)
        {
            var query = @"UPDATE [dbo].[BvPersonDeferredMonitoring] SET 
                            [EventsFile].Write(@EventsFile, null, 0), 
                            [Timestamp] = @Timestamp, 
                            [IsRecording] = @IsRecording, 
                            [IsComplete] = @IsComplete,
                            [ClientTimeUtc] = @ClientTimeUtc,
                            [ServerTimeUtc] = @ServerTimeUtc                    
                        WHERE ID=@RecordingId AND [Timestamp] < @Timestamp";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    RecordingId = recordingId,
                    EventsFile = package,
                    Timestamp = timestamp,
                    IsRecording = !completed,
                    IsComplete = completed,
                    ClientTimeUtc = clientUtcTime,
                    ServerTimeUtc = serverUtcTime
                });
            }
        }

        public async Task UpdateRecordingExtendedStatus(int companyId, int recordingId, DateTime endUtcTime, int its)
        {
            var query = @"UPDATE [dbo].[BvPersonDeferredMonitoring] SET 
                        [CallID] = NULL, 
                        [ExtendedStatus] = @ExtendedStatus, 
                        [interviewDuration] = DATEDIFF( SECOND, RecordCreationTime, @EndUtcTime )                    
                    WHERE ID=@RecordingId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    RecordingId = recordingId,
                    ExtendedStatus = its,
                    EndUtcTime = endUtcTime
                });
            }
        }
    }
}