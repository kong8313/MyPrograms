using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services;
using Dapper;
using System;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class TaskQueries(ISqlConnectionProvider sqlConnectionProvider) : ITaskQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider = sqlConnectionProvider;
        
        /// <summary>
        /// Small timeout for commands running in transaction that is holding exclusive lock for row in BvTasks.
        /// If there is a connection error while transaction is in progress - we want command to time out faster,
        /// rollback the transaction and release lock sooner instead of waiting for default 30 seconds.
        /// </summary>
        private const int CommandTimeoutSeconds = 5;

        public static readonly string[] Columns =
        {
            "SurveySID",
            "InterviewID",
            "PersonSID",
            "TimeCallDelivered",
            "State",
            //"TimeStateChanged",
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
            //"CurrentUtcTime",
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

        private static readonly string SelectQuery = $"SELECT {Columns.StringJoin(format: "t.[{0}]")} FROM [dbo].[BvTasks] t";
        //temp solution for TimeStateChanged, we set it only in insert query and not rewrite in update
        private static readonly string InsertQuery = $"INSERT INTO [dbo].[BvTasks]({Columns.StringJoin(format: "[{0}]")}, [TimeStateChanged]) VALUES({Columns.StringJoin(format: "@{0}")}, [dbo].GetUtcNow())";
        private static readonly string UpdateQuery = $"UPDATE [dbo].[BvTasks] SET {Columns.StringJoin(format: "[{0}] = @{0}")}";
        private static readonly string DeleteQuery = $"DELETE FROM [dbo].[BvTasks]";

        public async Task<IEnumerable<DbTask>> GetWebConsolePersonsWithNoCallsAsync(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var query = SelectQuery + " WHERE IsWebConsole = 1 AND InterviewState = 0";
            return await connection.QueryAsync<DbTask>(query);
        }

        public async Task<IEnumerable<DbTask>> GetTasksWithExpiredTransferFromIvrAsync(int companyId, DateTime transferExpiredTime)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var query = SelectQuery + @$" 
                LEFT JOIN [dbo].[BvPerson] p ON t.[PersonSID] = p.[SID] 
                WHERE  t.[InterviewState] = {(int)InterviewState.OUTGOING_TRANSFER} AND t.[TimeStateChanged] < @transferExpiredTime AND p.[Type] = {(int)AgentType.IvrAgent}";
            
            return await connection.QueryAsync<DbTask>(query, new { transferExpiredTime });
        }
            
        public async Task<IEnumerable<DbTask>> GetWebConsolePersonsByInterviewAsync(IDbConnection connection,
            int company, int surveyId, int interviewId)
        {
            var query = SelectQuery + " WHERE IsWebConsole = 1 AND SurveySID = @SurveyId AND InterviewId = @InterviewId";
            return await connection.QueryAsync<DbTask>(query, new { SurveyId = surveyId, InterviewId = interviewId });
        }

        public async Task<DbTask> TryGetByPersonIdAsync(int companyId, int personId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var query = SelectQuery + " WHERE PersonSID = @PersonId";

            return await connection.QuerySingleOrDefaultAsync<DbTask>(query, new { PersonId = personId });
        }

        public async Task<DbTask> TryGetByPersonIdWithXLockAsync(IDbConnection connection,
            IDbTransaction transaction, int personId)
        {
            var query = SelectQuery + " WITH(XLOCK, ROWLOCK) WHERE PersonSID = @PersonId";

            return await connection.QuerySingleOrDefaultAsync<DbTask>(query, new { PersonId = personId }, transaction, CommandTimeoutSeconds);
        }

        public DbTask TryGetByPersonId(IDbConnection connection,
            IDbTransaction transaction, int personId)
        {
            var query = SelectQuery + " WHERE PersonSID = @PersonId";

            return connection.QuerySingleOrDefault<DbTask>(query, new { PersonId = personId }, transaction, CommandTimeoutSeconds);
        }

        public void Insert(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            connection.Execute(InsertQuery, task, transaction, CommandTimeoutSeconds);
        }

        public void TryUpdate(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            var query = GetUpdateQuery(task.TimeStateChanged) + " WHERE PersonSID = @PersonSID";

            connection.Execute(query, task, transaction, CommandTimeoutSeconds);
        }

        public void TryDeleteByPersonId(IDbConnection connection, IDbTransaction transaction, int personId)
        {
            var query = DeleteQuery + " WHERE PersonSID = @PersonId";

            connection.Execute(query, new { PersonId = personId }, transaction, CommandTimeoutSeconds);
        }

        public async Task<DateTime> GetTimeCallDeliveredByPersonId(IDbConnection connection, int personId)
        {
            const string countQuery = "SELECT TimeCallDelivered FROM BvTasks WHERE [PersonSID] = @PersonSID";

            return await connection.QuerySingleOrDefaultAsync<DateTime>(countQuery, new { PersonSID = personId });
        }

        public async Task InsertAsync(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            await connection.ExecuteAsync(InsertQuery, task, transaction, CommandTimeoutSeconds);
        }

        public async Task TryUpdateAsync(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            var query = GetUpdateQuery(task.TimeStateChanged) + " WHERE PersonSID = @PersonSID";

            await connection.ExecuteAsync(query, task, transaction, CommandTimeoutSeconds);
        }

        private string GetUpdateQuery(DateTime? timeStateChanged)
        {
            return timeStateChanged == null ? UpdateQuery : $"{UpdateQuery}, [TimeStateChanged] = @TimeStateChanged";
        }

        public async Task TryDeleteByPersonIdAsync(IDbConnection connection, IDbTransaction transaction,
            int personId)
        {
            var query = DeleteQuery + " WHERE PersonSID = @PersonId";

            await connection.ExecuteAsync(query, new { PersonId = personId }, transaction, CommandTimeoutSeconds);
        }

        public async Task<int> GetLoggedInInterviewersCount(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            const string countQuery = "SELECT COUNT(*) FROM BvTasks LEFT JOIN BvPerson ON PersonSID = [SID] WHERE [Type] = @Type";

            return await connection.QuerySingleOrDefaultAsync<int>(countQuery, new { Type = (int)AgentType.LiveAgent });
        }
    }
}
