using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class BlackListQueries : IBlacklistQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public BlackListQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<bool> IsBlacklistEnabled(int companyId, int surveyId)
        {
            const string query = "SELECT IsTelephoneBlacklistSupported FROM BvSurvey WHERE [SID] = @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<bool>(query, new { SurveyId = surveyId });
            }
        }

        public async Task<bool> IsTelephoneNumberInBlacklist(int companyId, int surveyId, int interviewId)
        {
            const string query = "DECLARE @interviewTelephoneNumber NVARCHAR(255)\r\n" +
                                     "SET @interviewTelephoneNumber = (SELECT [dbo].RemoveNonNumericCharacters(TelephoneNumber) FROM BvInterview WHERE ID = @InterviewId AND SurveySID = @SurveyId)\r\n" +
                                     "SELECT IsFiltered FROM BvFnBlacklist_IsTelephoneNumberFiltered(@interviewTelephoneNumber)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<bool>(query, new { SurveyId = surveyId, InterviewId = interviewId });
            }
        }

        public async Task<bool> IsTelephoneNumberInBlacklist(int companyId, string telephoneNumber)
        {
            const string query = "SELECT IsFiltered FROM BvFnBlacklist_IsTelephoneNumberFiltered([dbo].RemoveNonNumericCharacters(@TelephoneNumber))";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<bool>(query, new { TelephoneNumber = telephoneNumber });
            }
        }
    }

}
