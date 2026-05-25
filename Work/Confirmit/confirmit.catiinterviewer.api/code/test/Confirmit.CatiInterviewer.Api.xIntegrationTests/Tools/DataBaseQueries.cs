using System;
using System.Data;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.TestFramework;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools
{
    internal class DataBaseQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly TestContext _context;

        public DataBaseQueries(ISqlConnectionProvider sqlConnectionProvider, TestContext context)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
            _context = context;
        }

        public async Task<ActivityLogEntry> FindLastActivityLogAsync(
            int companyId,
            int interviewerSid,
            int eventTypeId,
            string eventName)
        {
            const string query =
                "SELECT TOP (1) EventTypeId, EventTypeName, ServerName, CompanyId, SurveyId, SurveyName AS ProjectId, InterviewerSid, StartTime, FinishTime, Duration, PhoneNumber, Details, InterviewId " +
                "FROM [dbo].[CatiInterviewerActivity] " +
                "WHERE CompanyId = @CompanyId AND InterviewerSid = @InterviewerSid AND EventTypeId = @EventTypeId AND EventTypeName = @EventTypeName " +
                "ORDER BY StartTime DESC";

            using var connection = _sqlConnectionProvider.ConfirmlogConnection;

            var command = new CommandDefinition(query,
                new
                {
                    CompanyId = companyId, InterviewerSid = interviewerSid, EventTypeId = eventTypeId,
                    EventTypeName = eventName
                });

            return await connection.QueryFirstOrDefaultAsync<ActivityLogEntry>(command);
        }

        public async Task<DbLoginGroup> TryGetLoginGroupByPersonIdAsync(int companyId, int personId)
        {
            var query = $"SELECT {DbLoginGroup.Columns.StringJoin(format: "[{0}]")} FROM [dbo].[BvLoginGroup]"
                        + " WHERE PersonSID = @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<DbLoginGroup>(query, new { PersonId = personId });
            }
        }

        public InterviewHistory TryGetLastInterviewHistory(int companyId, string projectId, int interviewId)
        {
            var query = $"SELECT {DbInterviewHistory.Columns.StringJoin(format: "[{0}]")} FROM [dbo].[BvHistory] JOIN [dbo].[BvSurvey] s ON s.SID = SurveyId"
                        + " WHERE s.Name = @ProjectId AND InterviewId = @InterviewId ORDER BY ID DESC";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return connection.QueryFirstOrDefault<InterviewHistory>(query,
                    new { ProjectId = projectId, InterviewId = interviewId });
            }
        }

        public async Task<Confirmit.CatiInterviewer.Api.DAL.Models.DbTask> TryGetFullTaskByPersonIdAsync(int companyId, int personId)
        {
            var query = $"SELECT {DbTask.FullColumns.StringJoin(format: "[{0}]")} FROM [dbo].[BvTasks]"
                        + " WHERE PersonSID = @PersonId ORDER BY PersonSID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<Confirmit.CatiInterviewer.Api.DAL.Models.DbTask>(query,
                    new { PersonId = personId });
            }
        }
        
        public async Task<DbTask> TryGetTaskByPersonIdAsync(int companyId, int personId)
        {
            var query = $"SELECT {DbTask.Columns.StringJoin(format: "[{0}]")} FROM [dbo].[BvTasks]"
                        + " WHERE PersonSID = @PersonId ORDER BY PersonSID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<DbTask>(query,
                    new { PersonId = personId });
            }
        }

        public async Task<DbBreakHistory> TryGetLastBreakHistoryAsync(int companyId, int interviewerId)
        {
            var query = $"SELECT {DbBreakHistory.Columns.StringJoin(format: "[{0}]")} FROM [dbo].[BvTimeBreaksHistory]"
                        + " WHERE InterviewerId = @InterviewerId ORDER BY ID DESC";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<DbBreakHistory>(query,
                    new { InterviewerId = interviewerId });
            }
        }

        public async Task<DbInterview> GetInterviewByTelehoneAsync(string surveyTag, string telephoneNumber)
        {
            var survey = _context.Surveys[surveyTag];
            var query = $"SELECT {DbInterview.Columns.StringJoin(format: "i.[{0}]")} FROM [BvInterview] i INNER JOIN BvSurvey s ON i.SurveySID = s.SID"
                        + " WHERE i.SurveySID = @SurveyId AND TelephoneNumber = @TelephoneNumber";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_context.Company.Id))
            {
                return await connection.QueryFirstOrDefaultAsync<DbInterview>(query,
                    new { SurveyId = survey.SurveyId, TelephoneNumber = telephoneNumber });
            }
        }

        public async Task<DbInterview> GetInterviewAsync(string interviewTag)
        {
            var interview = _context.Interviews[interviewTag];
            var query = $"SELECT {DbInterview.Columns.StringJoin(format: "i.[{0}]")} FROM [BvInterview] i INNER JOIN BvSurvey s ON i.SurveySID = s.SID"
                        + " WHERE ID = @InterviewId AND s.Name = @ProjectId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_context.Company.Id))
            {
                return await connection.QueryFirstOrDefaultAsync<DbInterview>(query,
                    new { ProjectId = interview.Survey.ProjectId, InterviewId = interview.Id });
            }
        }

        public async Task<DbPersonSessionHistory> TryGetLastPersonSessionHistoryAsync(int interviewerId)
        {
            var query = $"SELECT {DbPersonSessionHistory.Columns.StringJoin(format: "[{0}]")} FROM [CatiInterviewerSessionHistory]"
                        + " WHERE InterviewerId = @InterviewerId ORDER BY SessionId DESC";

            using (var connection = _sqlConnectionProvider.ConfirmlogConnection)
            {
                return await connection.QueryFirstOrDefaultAsync<DbPersonSessionHistory>(query,
                    new { InterviewerId = interviewerId });
            }
        }

        public async Task<int> TryGetSurveyIdByProjectIdAsync(int companyId, string projectId)
        {
            var query = "SELECT SID FROM [dbo].[BvSurvey] WHERE Name = @ProjectId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query,
                    new { ProjectId = projectId });
            }
        }

        public async Task AssignResourceToInterviewAsync(int companyId, int surveyId, int interviewId, int personId)
        {
            var query = "EXEC BvSpAssignment_Insert @SID, @SurveySid, @InterviewId, @PersonId, @RoleId, @FromCall, @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    SID = 0, // Always 0,
                    SurveySid = surveyId,
                    InterviewId = interviewId,
                    PersonId = personId,
                    RoleId = 2, // Interviewer role id that is not actually used 
                    FromCall = 1,
                    CallCenterId = 1 // Default id
                });
            }
        }

        public async Task<DbActiveDial> GetActiveDialBySurveyIdAndInterviewIdAsync(int companyId, int surveyId, int interviewId)
        {
            var query = $"SELECT {DbActiveDial.Columns.StringJoin(format: "[{0}]")} FROM [BvActiveDial]"
                        + " WHERE SurveyId = @SurveyId AND InterviewId = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<DbActiveDial>(query,
                    new { InterviewId = interviewId, SurveyId = surveyId });
            }
        }

        public async Task<DbActiveDial> GetActiveDialByIdAsync(int companyId, int activeDialId)
        {
            var query = $"SELECT {DbActiveDial.Columns.StringJoin(format: "[{0}]")} FROM [BvActiveDial]"
                        + " WHERE Id = @Id";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<DbActiveDial>(query,
                    new { Id = activeDialId });
            }
        }

        public async Task<int> GetCallIdBySurveyIdAndInterviewIdAsync(int companyId, int surveyId, int interviewId)
        {
            var query = "SELECT ID FROM [BvSvySchedule]"
                        + " WHERE SurveySID = @SurveyId AND InterviewID = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query,
                    new { InterviewId = interviewId, SurveyId = surveyId });
            }
        }

        public async Task<Call> GetCallAsync(string interviewTag)
        {
            var interview = _context.Interviews[interviewTag];
            var query = "SELECT ID as Id, SurveySID as SurveyId, InterviewID as InterviewId, " +
                        "TimeInShift, ExpireTime as TimeToExpire, Priority, ApptID as AppointmentId, " +
                        "ExplicitType as ResourceType, RuleNumber, OldPriority, " +
                        "ConditionValue, CellId, DialTypeId, Type, DialerId, ActiveDialId " +
                        "FROM BvSvySchedule " +
                        "WHERE SurveySID = @SurveyId AND InterviewId = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_context.Company.Id))
            {
                return await connection.QuerySingleOrDefaultAsync<Call>(query,
                    new { SurveyId = interview.Survey.SurveyId, InterviewId = interview.Id });
            }
        }

        public async Task ResolveChatAsync(int companyId, int chatId)
        {
            var query = $"UPDATE BvConversations SET Resolved = 1 WHERE Id = @ChatId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query,
                    new { ChatId = chatId });
            }
        }

        public async Task<bool> GetChatResolveStatusAsync(int companyId, int chatId)
        {
            var query = $"SELECT Resolved FROM BvConversations WHERE Id = @ChatId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstAsync<bool>(query,
                    new { ChatId = chatId });
            }
        }

        public async Task SetItsInSurveyAsync(string projectId, int interviewId, int its)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            string query = $@"
                UPDATE {surveyConnectionInfo.SchemaName}.response_control 
                SET its = @Its 
                WHERE respid = @Respid";

            await using (var connection = surveyConnectionInfo.Connection)
            {
                await connection.ExecuteAsync(query, new
                {
                    RespId = interviewId,
                    Its = its,
                });
            };
        }

        public async Task ChangePersonTypeAsync(int companyId, int personId, int type)
        {
            var query = $"UPDATE [BvPerson] SET [Type] = @type WHERE [SID] = @personId";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new { type, personId });
        }

        public async Task SetAdministrativeGroupAsync(int companyId, PersonGroup group)
        {
            var query = $"BvSpPersonGroup_Update";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query,
                new {
                    SID = group.Id,
                    Name = group.Name,
                    Description = "",
                    InboundCallBehavior = 0,
                    CallTransferBehavior = group.TransferBehavior,
                    IsAdministrative = true
                }, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> GetPersonsTaskCountAsync(int companyId, int  personId)
        {
            var query = $"SELECT COUNT(*) FROM BvTasks WHERE [PersonSID] = @personId";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QuerySingleAsync<int>(query, new { personId });
        }

        public async Task<int> GetTasksCountAsync(int companyId, int personId, int surveyId, int interviewState)
        {
            var query = $"SELECT COUNT(*) FROM BvTasks WHERE [PersonSID] = @personId AND SurveySID = @surveyId AND [InterviewState] = @interviewState";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QuerySingleAsync<int>(query, new { personId, surveyId, interviewState });
        }

        public async Task<int> GetSurveysTaskCountAsync(int companyId, int surveyId)
        {
            var query = $"SELECT COUNT(*) FROM BvTasks WHERE SurveySID = @surveyId";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QuerySingleAsync<int>(query, new { surveyId });
        }

        public async Task RemoveSettingAsync(int companyId, string name)
        {
            var query = $"DELETE FROM [BvSystemSettings] WHERE [SystemName] = @name";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new { name });
        }
        
        public async Task SetOrderNumberForInterviewerSearchableFieldAsync(int companyId, int surveyId, string fieldName, int orderNumber)
        {
            var query = $"UPDATE [BvSearchableFieldsOrdered] SET [OrderNumber] = @orderNumber WHERE [SurveyId] = @surveyId AND [FieldName] = @fieldName";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new { surveyId, fieldName, orderNumber });
        }

        public async Task SetDialerFeaturesAsync(int companyId, int dialerId, string name, bool value)
        {
            var query = @"IF EXISTS (SELECT 1 FROM [BvDialerFeatures] WHERE Name = @Name and DialerId = @DialerId)
            UPDATE BvDialerFeatures SET Value = @Value WHERE Name = @Name and DialerId = @DialerId;
            ELSE
                INSERT INTO BvDialerFeatures (DialerId, Name, Value) VALUES (@DialerId, @Name, @Value)";

            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new { Name = name, DialerId = dialerId, Value = value ? 1 : 0 });
        }
        
        public async Task UpdateCallShiftTypeAsync(int companyId, int surveyId, int interviewId, int shiftTypeId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var updateCallQuery = @"
                    UPDATE [BvSvySchedule]
                    SET [ShiftTypeId] = @ShiftTypeId
                    WHERE [SurveySID] = @SurveyId AND [InterviewID] = @InterviewId";
            await connection.ExecuteAsync(updateCallQuery, new { SurveyId = surveyId, InterviewId = interviewId, ShiftTypeId = shiftTypeId });
        }
        
        public async Task<int> GetShiftZoneIdAsync(int companyId, int shiftTypeId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var selectShiftId = @"SELECT ObjectID FROM BvShiftType where ID = @ID";
            var shiftId = await connection.ExecuteScalarAsync<int>(selectShiftId, new { ID = shiftTypeId });
            
            var selectShiftzoneId = @"SELECT ID FROM [BvShiftZones] WHERE ShiftTypeID = @ShiftId AND TimeZoneID = 1";
            return await connection.ExecuteScalarAsync<int>(selectShiftzoneId, new { ShiftId = shiftId });
        }
        
        public async Task<string> GetResponseInSurveyInterviewAsync(int companyId, int interviewId, int surveyId, string fieldName)
        {
            string query = $@"
                SELECT {fieldName}
                FROM BvHistory
                WHERE InterviewId = @InterviewId AND SurveyId = @SurveyId;";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<string>(query, new
                {
                    InterviewId = interviewId,
                    SurveyId = surveyId,
                });
            };
        }

        public async Task<int> CheckHistoryRecordExists(int companyId, int interviewId, int surveyId)
        {
            string query = @"
                SELECT count(*)
                FROM BvHistory
                WHERE InterviewId = @InterviewId AND SurveyId = @SurveyId;";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new
                {
                    InterviewId = interviewId,
                    SurveyId = surveyId,
                });
            }
        }

        public async Task SetResponseInSurveyInterviewAsync(string projectId, int interviewId, string fieldName, string response)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);
            
            var query = $@"
    MERGE {surveyConnectionInfo.SchemaName}.response1 AS target
    USING (SELECT @RespId AS respid, @Response AS ResponseValue) AS source
    ON target.respid = source.respid
    WHEN MATCHED THEN
        UPDATE SET target.{fieldName} = source.ResponseValue
    WHEN NOT MATCHED THEN
        INSERT (responseid, respid, {fieldName})
        VALUES (source.respid, source.respid, source.ResponseValue);
";

            await using (var connection = surveyConnectionInfo.Connection)
            {
                await connection.ExecuteAsync(query, new
                {
                    RespId = interviewId,
                    Response = response
                });
            }
        }
    }

    internal class DbLoginGroup
    {
        public int PersonSID { get; set; }
        public int ObjectSID { get; set; }
        public int SurveySID { get; set; }
        public byte DialTypeId { get; set; }

        public static readonly string[] Columns =
        {
            "PersonSID",
            "ObjectSID",
            "SurveySID",
            "DialTypeId"
        };
    }

    internal class DbInterviewHistory
    {
        public static readonly string[] Columns =
        {
            "ID",
            "SurveyId",
            "TelephoneNumber",
            "FiredTime",
            "InterviewId",
            "ITS",
            "AppointmentID",
            "WaitingTime",
            "ConfirmitDuration",
            "Duration",
            "BatchId",
            "PersonSID",
            "RoleID",
            "CallCenterID",
            "OpenEndReviewDuration",
            "LinkedInterviewSessionId",
            "CallAttemptNumber"
        };
    }

    internal class DbBreakHistory
    {
        public static readonly string[] Columns =
        {
            "ID",
            "CallCenterId",
            "InterviewerId",
            "SurveyId",
            "BreakTypeId",
            "StartTime",
            "Duration",
            "DialTypeId",
        };

        public int ID { get; set; }
        public int CallCenterId { get; set; }
        public int InterviewerId { get; set; }
        public int SurveyId { get; set; }
        public int BreakTypeId { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public int DialTypeId { get; set; }
    }

    internal class DbPersonSessionHistory
    {
        public static readonly string[] Columns =
        {
            "SessionId", "CompanyId", "CallCenterId", "InterviewerId", "LoginTime", "LogoutTime", "DialTypeId"
        };

        public int SessionId { get; set; }
        public int CompanyId { get; set; }
        public int InterviewerId { get; set; }
        public int CallCenterId { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime LogoutTime { get; set; }
        public DialType DialType { get; set; }
    }

    internal class DbTask
    {
        public static readonly string[] FullColumns =
        {
            "SurveySID",
            "InterviewID",
            "PersonSID",
            "TimeCallDelivered",
            "State",
            "TimeStateChanged",
            "TzID",
            "DiallingMode",
            "CallOutcome",
            "InterviewState",
            "StatusLogout",
            "LoggedInToDialerState",
            "IsLoginRCToDialer",
            "CallID",
            "LastKeepAliveTime",
            "ProblemId",
            "LockTime",
            "StationId",
            "StartTime",
            "AuthenticationKey",
            "StartSessionTime",
            "EncryptionKey",
            "EncryptionIV",
            "DialerId",
            "StationExtensionNumber",
            "IsDialerAgentLocal",
            "CallCenterID",
            "SessionId",
            "NewSurveySID",
            "DialTypeId",
            "OpenEndReviewStartTime",
            "CurrentUtcTime",
            "CallType",
            "LinkedCallId",
            "LinkedChain",
            "LinkedInterviewSessionId",
            "SelectedSurveyId",
            "JsonContext",
            "CallConnectionState",
            "BreakTypeId",
            "IsWebConsole",
            "JsonWebConsoleState",
        };

        public static readonly string[] Columns =
        {
            "StationId",
            "TimeStateChanged",
            "LastKeepAliveTime",
            "CallType",
            "State",
            "InterviewState",
            "BreakTypeId",
            "CallCenterID",
            "SurveySID"
        };

        public DateTime TimeStateChanged { get; set; }
        public string StationId { get; set; }
        public DateTime? LastKeepAliveTime { get; set; }
        public CallTypes CallType { get; set; }
        public string State { get; set; }
        public int InterviewState { get; set; }
        public int? BreakTypeId { get; set; }
        public int CallCenterID { get; set; }
        public int SurveySID { get; set; }
        public int StatusLogout { get; set; }
        public int  LoggedInToDialerState { get; set; }
    }

    internal class DbInterview
    {
        public static readonly string[] Columns =
        {
            "TransientState"
        };
        public int TransientState { get; set; }
    }

    internal class DbActiveDial
    {
        public static readonly string[] Columns =
        {
            "Id",
            "InitialSurveyId",
            "SurveyId",
            "CampaignId",
            "InterviewId",
            "CallId"
        };
        public int Id { get; set; }
        public int InitialSurveyId { get; set; }
        public int SurveyId { get; set; }
        public long CampaignId { get; set; }
        public int InterviewId { get; set; }
        public int CallId { get; set; }
    }
}
