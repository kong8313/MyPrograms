using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class RecordedInterviewsQueries
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public RecordedInterviewsQueries(
            CatiDatabaseContextProvider databaseContextProvider,
            ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContextProvider.GetReadonlyDbContext();
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<BvPersonDeferredMonitoring> GetPersonDeferredMonitoringById(int id)
        {
            return await _databaseContext.BvPersonDeferredMonitoring.Where(x => x.Id == id).SingleOrDefaultAsync();
        }

        public IQueryable<RecordedInterview> GetRecordedInterviews(string userName, bool admin, int? callCenterId)
        {
            var stateGroupId = _databaseContext.BvStateGroup.Min(x => x.Id);
            var query =
                @"
                SELECT 
                def.ID, 
                def.PersonSID, 
                def.SurveySID, 
                def.HasAudio, 
                def.InterviewID, 
                def.ExtendedStatus, 
                st.Name AS ExtendedStatusName, 
                def.TimeStamp, 
                survey.Name AS SurveyName, 
                survey.Description AS SurveyConfirmitName, 
                person.Name AS PersonLogin,	
                person.FullName AS PersonName, 
                def.RespondentName, 
                def.TelephoneNumber,
                def.CallCenterID, 
                vcc.Name AS CallCenterName, 
                def.InterviewDuration,
                def.IsOldInterface,
                def.IsRetained,
                def.Comment
                FROM BvPersonDeferredMonitoring AS def 
                    INNER JOIN BvSurvey AS survey ON def.SurveySID = survey.SID
                    INNER JOIN BvUserSurveyPermission AS perm ON perm.SurveySID = def.SurveySID
                    LEFT JOIN BvPerson AS person ON person.SID = def.PersonSID
                    left JOIN BvCallCenter AS vcc ON def.[CallCenterId] = vcc.[ID]
                    left JOIN BvState AS st ON def.ExtendedStatus = st.StateID AND st.StateGroupID = {0}
                WHERE def.IsComplete = 1 AND perm.UserName = {1} AND survey.State <> 2";
            
            if (!admin)
            {
                if (callCenterId != null)
                {
                    query += " AND def.[CallCenterID] = {2}";
                }
                
                query += " AND vcc.[HidePii] = 0";
            }
            
            return _databaseContext.RecordedInterview.FromSqlRaw(SqlHints.Recompile + query, stateGroupId, userName, callCenterId);
        }

        public async Task<RecordedInterviewEvents> GetDeferredMonitoringEvents(int companyId, int recordId)
        {
            var query = "SELECT EventsFile, HasAudio, ServerTimeUtc, ClientTimeUtc " +
                        "FROM BvPersonDeferredMonitoring " +
                        "WHERE ID=@RecordId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<RecordedInterviewEvents>(query, new { RecordId = recordId });
            }
        }

        public async Task<RecordedInterviewDTO> GetRecordingDataByRecordId(int companyId, int recordId)
        {
            var query = "SELECT Name as InterviewerName, IsRetained, Comment " +
                        "FROM BvPersonDeferredMonitoring " +
                        "LEFT JOIN BvPerson ON PersonSID = SID " +
                        "WHERE ID=@RecordId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<RecordedInterviewDTO>(query, new { RecordId = recordId });
            }
        }

        public async Task<int> ChangeRecordedInterviewRetentionStatus(int companyId, int recordId, string comment, bool isMarkedForRetention)
        {
            var query = "UPDATE BvPersonDeferredMonitoring " +
                    "SET IsRetained = @IsMarkedForRetention, Comment = @Comment " +
                    "WHERE ID = @RecordId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteAsync(query, new { RecordId = recordId, IsMarkedForRetention = isMarkedForRetention, Comment = comment });
            }
        }

        public async Task<int> GetNumberOfRetainedRecordings(int companyId)
        {
            var query = "SELECT COUNT(*) FROM BvPersonDeferredMonitoring " +
                "INNER JOIN BvSurvey AS survey ON SurveySID = survey.SID WHERE IsRetained = 1 AND survey.State <> 2";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }

        public async Task<int> GetNumberOfRetainedRecordingsBySurvey(int companyId, int surveySid)
        {
            var query = "SELECT COUNT(*) FROM BvPersonDeferredMonitoring WHERE IsRetained = 1 AND SurveySID = @SurveySID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { SurveySID = surveySid });
            }
        }

        public async Task<RecordingRetainedStatus> GetRecordingRetainedStatusWithProjectId(int companyId, int recordingId)
        {
            var query = @"SELECT 
                survey.Name AS ProjectId, 
                def.IsRetained,
                def.SurveySID,
                def.InterviewID
                FROM BvPersonDeferredMonitoring AS def 
	            INNER JOIN BvSurvey AS survey ON def.SurveySID = survey.SID
                WHERE def.ID = @RecordId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<RecordingRetainedStatus>(query, new { RecordId = recordingId });
            }
        }

        public async Task<IReadOnlyCollection<BvPersonDeferredMonitoring>> GetRecordingDataByInterviewId(int companyId, int surveySid, int interviewId)
        {
            var query = @"SELECT * 
                FROM BvPersonDeferredMonitoring 
                WHERE SurveySID = @SurveySid AND InterviewID = @InterviewId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvPersonDeferredMonitoring>(query, new { SurveySid = surveySid, InterviewId = interviewId })).ToList();
            }
        }
        
        
        public async Task<string> GetProjectIdByRecordingId(int companyId, int recordingId)
        {
            var query = @"SELECT Name 
                FROM BvPersonDeferredMonitoring
	            INNER JOIN BvSurvey survey on SurveySID = survey.SID 
	            Where ID = @RecordingId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<string>(query, new { RecordingId = recordingId });
            }
        }
    }
}
