using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class SurveyQueries : ISurveyQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        private const string SelectedColumnClause =
            "SELECT SID as Id, Name as ProjectId, Description as Name, StateGroupID as StateGroupId, InterviewScreenRecording as AutoStartRecording, " +
            "IsRespondentsDynamicCreationAllowed, DialMode as DialingMode, RecWholeInt as IsWholeInterviewRecordingEnabled, State, " +
            "InternalTransferType, ExternalTransferType, ClusteredQuotaName, IsLiveMonitoringEnabled ";

        private const string SelectQuery = SelectedColumnClause + "FROM BvSurvey";

        public SurveyQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Survey> GetAsync(int companyId, int surveyId)
        {
            var query = SelectQuery + " WHERE SID = @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Survey>(query, new { SurveyId = surveyId});
            }
        }

        public async Task<Survey> GetAsync(int companyId, string projectId)
        {
            var query = SelectQuery + " WHERE Name = @ProjectId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Survey>(query, new { ProjectId = projectId });
            }
        }

        public async Task<IEnumerable<Survey>> GetSurveysByIdsAsync(int companyId, IEnumerable<int> surveyIds)
        {
            var query = SelectQuery + $" WHERE SID IN ({string.Join(", ", surveyIds)})";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<Survey>(query);
            }
        }

        public async Task<IEnumerable<Survey>> GetOpenedSurveysForInterviewer(int companyId, int personId)
        {
            var query = "CREATE TABLE #OpenedSurveys([SID] INT, [Name] NVARCHAR (255))\r\n" +
                        "INSERT #OpenedSurveys EXEC BvSpGetOpenedSurveys @PersonSID\r\n" +
                        ";WITH surveys as ( SELECT s.* FROM BvSurvey s JOIN #OpenedSurveys o on s.[SID] = o.[SID])" +
                        SelectedColumnClause + "FROM surveys s ORDER BY Id DESC ";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<Survey>(query, new { PersonSID = personId });
            }
        }

        public async Task<ExtendedStatusInfo> GetExtendedStatusAsync(int companyId, int stateGroupId,
            int extendedStatus)
        {
            var query = "SELECT StateGroupId, StateId, Priority, Name FROM BvState WHERE StateGroupId = @StateGroupId AND StateId = @StateId";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ExtendedStatusInfo>(query, new { StateGroupId = stateGroupId, StateId = extendedStatus });
            }
        }

        public async Task<(int defaultLanguageId, IReadOnlySet<int> surveyLanguageIds)> GetLanguages(int companyId, string projectId)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            int defaultLanguageId;
            IReadOnlySet<int> surveyLanguages;

            using (var connection = surveyConnectionInfo.Connection)
            {
                connection.OpenWithRetry();
                var defaultLangQuery = $"SELECT [default_lang_id] FROM [{surveyConnectionInfo.SchemaName}].[survey]";
                defaultLanguageId = await connection.QuerySingleOrDefaultAsync<int>(defaultLangQuery);

                var allSurveyLanguagesQuery = $"SELECT [lang] FROM [{surveyConnectionInfo.SchemaName}].[survey_lang]";
                surveyLanguages = (await connection.QueryAsync<int>(allSurveyLanguagesQuery)).ToHashSet();
            }

            return (defaultLanguageId, surveyLanguages);
        }

        public async Task<string> GetRespondentLanguageId(int companyId, string projectId, int respondentId)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            var langQuery = @$"
                            DECLARE @sqlQuery NVARCHAR(MAX);

                            IF COL_LENGTH('{surveyConnectionInfo.SchemaName}.respondent', 'language') IS NOT NULL
                            BEGIN
                                SET @sqlQuery = N'SELECT ' + QUOTENAME(@ColumnName) + N' FROM ' + QUOTENAME(@Schema) + N'.' + QUOTENAME(@TableName) + N' WHERE respid = @Respid';
                                EXEC sp_executesql @sqlQuery, N'@Respid INT', @Respid;
                            END
                                ELSE
                            BEGIN
                                SELECT NULL
                            END";

            using (var connection = surveyConnectionInfo.Connection)
            {
                connection.OpenWithRetry();
                return await connection.QuerySingleAsync<string>(langQuery, new
                {
                    Respid = respondentId,
                    TableName = "respondent",
                    ColumnName = "language",
                    Schema = surveyConnectionInfo.SchemaName
                });
            }
        }

        public async Task<AggregatedSurveyStats> GetAggregatedSurveyMetrics(int companyId, int surveyId)
        {
            var query = @"SELECT StrikeRate1h, CountCalls1h, AvgDuration1h 
                          FROM BvAggregateSurveyAlertStatus 
                          WHERE SID = @SurveySID";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<AggregatedSurveyStats>(query, new { SurveySID = surveyId });
            }
        }

        public async Task<int> GetTotalInterviewsByITS(int companyId, int surveyId, CallOutcome callOutcome)
        {
            var query = @"SELECT Cnt
                          FROM BvSampleStatusSummary 
                          WHERE SurveySID = @SurveySID
                          AND ITS = @ITS
                          AND IsCati = 1";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { SurveySID = surveyId, ITS = (int)callOutcome });
            }
        }
        
        public async Task<int?> GetSurveyTarget(int companyId, int surveyId)
        {
            var query = @"SELECT Target
                          FROM BvSurvey 
                          WHERE SID = @SurveySID";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int?>(query, new { SurveySID = surveyId });
            }
        }
    }
}
