using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class TaskQueries : ITaskQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        
        private static readonly string SelectInterviewerActivityDataQuery = $"SELECT t.SurveySID as SurveyId, " +
                                                                            $"s.Name as ProjectId, t.InterviewID as InterviewId, " +
                                                                            $"s.Description as ProjectName, t.InterviewID as InterviewId, " +
                                                                            $"t.PersonSID as PersonId, t.TimeCallDelivered, " +
                                                                            $"t.State, t.TimeStateChanged, t.TzID as TimezoneId, " +
                                                                            $"t.DiallingMode as DialingMode, t.CallOutcome, " +
                                                                            $"t.InterviewState, t.StatusLogout, t.LoggedInToDialerState, " +
                                                                            $"t.IsLoginRCToDialer as IsPredictive, t.CallID as CallId, " +
                                                                            $"t.LastKeepAliveTime, t.ProblemId, t.LockTime, " +
                                                                            $"t.StationId, t.StartTime, t.StartSessionTime, " +
                                                                            $"t.DialerId, t.StationExtensionNumber, t.CallCenterID as CallCenterId, " +
                                                                            $"t.SessionId, t.NewSurveySID as NewSurveyId, t.DialTypeId, " +
                                                                            $"t.OpenEndReviewStartTime, t.CallType, t.LinkedCallId, " +
                                                                            $"t.SelectedSurveyId, t.CallConnectionState, t.BreakTypeId, " +
                                                                            $"t.JsonContext, " +
                                                                            $"t.IsWebConsole FROM BvTasks t LEFT JOIN BvSurvey s ON t.SurveySID = s.SID";

        public TaskQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int personId)
        {
            var query = SelectInterviewerActivityDataQuery + " WHERE t.PersonSID = @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var data = await connection.QuerySingleOrDefaultAsync<InterviewerActivityData>(query, new { PersonId = personId });
                if (data != null)
                {
                    data.Context = data.JsonContext != null ? JsonConvert.DeserializeObject<TaskContext>(data.JsonContext) : new TaskContext();
                }

                return data;
            }
        }
        
        public async Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int surveyId, int interviewId)
        {
            var query = SelectInterviewerActivityDataQuery + " WHERE t.SurveySID = @surveyId AND t.InterviewID = @interviewId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var data = await connection.QuerySingleOrDefaultAsync<InterviewerActivityData>(query, new { surveyId, interviewId });
                if (data != null)
                {
                    data.Context = data.JsonContext != null ? JsonConvert.DeserializeObject<TaskContext>(data.JsonContext) : new TaskContext();
                }

                return data;
            }
        }

        public async Task<BvTasks> GetByPerson(int companyId, int personId)
        {
            var query = "SELECT * FROM BvTasks WHERE PersonSID = @PersonId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QuerySingleOrDefaultAsync<BvTasks>(query, new { PersonId = personId });
        }
        
        public async Task UpdateContext(int companyId, int personId, string jsonContext)
        {
            var query = "UPDATE BvTasks SET JsonContext = @JsonContext WHERE PersonSID = @PersonId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.QueryAsync(query, new { PersonId = personId, JsonContext = jsonContext });
        }

        public async Task UpdateLinkedCallId(int companyId, int personId, int? linkedCallId)
        {
            var query = "UPDATE BvTasks SET LinkedCallId = @LinkedCallId WHERE PersonSID = @PersonId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.QueryAsync(query, new { PersonId = personId, LinkedCallId = linkedCallId });
        }
        
        public class BvSpSetNextInterviewForPersonEntity
        {
            public int? CallId{get;set;}
            public int? SurveyId{get;set;}
            public int? InterviewId{get;set;}
            public int? ActiveDialId{get;set;}
        }
        
        public async Task<int?> SetNextInterviewForPerson(
            int companyId, int interviewerId, int surveyId, int interviewId, int assignmentListMode)
        {
            var query = "EXEC BvSpSetNextInterviewForPerson @PersonId, @SurveySid, @InterviewId, @AssignmentMode";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var call = await connection.QueryFirstOrDefaultAsync<BvSpSetNextInterviewForPersonEntity>(
                query, 
                new 
                { 
                    PersonId = interviewerId,
                    SurveySid = surveyId, 
                    InterviewId = interviewId,
                    AssignmentMode = assignmentListMode
                });

            return call?.CallId;
        }
        
        public async Task<int?> SetNextLinkedInterviewToPrevious(
            int companyId, int interviewerId, int surveyId, int interviewId, int assignmentListMode)
        {
            var query = "EXEC BvSpSetNextInterviewForPerson @PersonId, @SurveySid, @InterviewId, @AssignmentMode";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var call = await connection.QueryFirstOrDefaultAsync<BvSpSetNextInterviewForPersonEntity>(
                query, 
                new 
                { 
                    PersonId = interviewerId,
                    SurveySid = surveyId, 
                    InterviewId = interviewId,
                    AssignmentMode = assignmentListMode
                });

            return call?.CallId;
        }

        public async Task UpdateActiveQuestion(int companyId, string projectId, int interviewerId, string questionId, DateTime showTime)
        {
            var query = "EXEC BvSpTask_UpdateActiveQuestion @ProjectId, @InterviewerId, @QuestionId, @ShowTime";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.QueryAsync(query, new { ProjectId = projectId, InterviewerId = interviewerId, QuestionId = questionId, ShowTime = showTime });
        }

        public async Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId, InterviewState interviewState)
        {
            var query = @"SELECT BvPerson.Name, STRING_AGG (BvPersonGroup.Name, ',') AS GroupNames 
                         FROM [BvTasks]
                         INNER JOIN [BvPerson] ON PersonSID = BvPerson.SID
						 INNER JOIN BvMembership ON PersonSID = ObjectSID
                         INNER JOIN [BvPersonGroup] ON ContainerSid = BvPersonGroup.SID
                         WHERE [InterviewState] = @InterviewState AND BvPerson.CallCenterId = @CallCenterId AND datediff(SECOND, TimeStateChanged, CurrentUtcTime) > @MinDurationInSeconds
                         Group by BvPerson.Name";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<(string InterviewerName, string InterviewerGroups)>(query, new
                {
                    CallCenterId = callCenterId,
                    MinDurationInSeconds = minDurationInMinutes * 60,
                    InterviewState = interviewState
                }))
                    .Select(x => new InterviewerWithGroups() { 
                        Name = x.InterviewerName, 
                        GroupNames = x.InterviewerGroups.Split(",") 
                    })
                    .ToList();
            }
        }

        public async Task<List<InterviewerWithGroups>> GetInterviewersInWaitingCallState(int companyId, int minDurationInMinutes, int callCenterId)
        {
            var query = @"SELECT BvPerson.Name, STRING_AGG (BvPersonGroup.Name, ',') AS GroupNames 
                         FROM [BvTasks]
                         INNER JOIN [BvPerson] ON PersonSID = BvPerson.SID
						 INNER JOIN [BvMembership] ON PersonSID = ObjectSID
                         INNER JOIN [BvPersonGroup] ON ContainerSid = BvPersonGroup.SID
                         WHERE [InterviewState] = @InterviewState 
                         AND BvPerson.CallCenterId = @CallCenterId 
                         AND datediff(SECOND, TimeStateChanged, CurrentUtcTime) > @MinDurationInSeconds
                         AND BreakTypeId IS NULL
                         Group by BvPerson.Name";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<(string InterviewerName, string InterviewerGroups)>(query, new
                {
                    CallCenterId = callCenterId,
                    MinDurationInSeconds = minDurationInMinutes * 60,
                    InterviewState = InterviewState.WAITING
                }))
                    .Select(x => new InterviewerWithGroups() { 
                        Name = x.InterviewerName, 
                        GroupNames = x.InterviewerGroups.Split(",") 
                    })
                    .ToList();
            }
        }

        public async Task<int> GetActiveInterviewersCountBySurvey(int companyId, int surveyId)
        {
            var query = "SELECT COUNT(*) FROM BvTasks where SurveySID = @SurveyId";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { SurveyId = surveyId });
            }
        }
    }
}
