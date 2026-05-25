using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Confirmit.Cati.Agent.Domain.DataAccess.Database.Utils;
using Confirmit.Cati.Agent.Domain.Services;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class ReviewerQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public ReviewerQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task UpdateSessionStatus(int companyId, int surveyId, IEnumerable<int> interviewIds, byte status)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql =
                @"UPDATE dbo.[BvInterview] 
                SET [ReviewStatus] = @Status 
                FROM @Interviews AS i 
                WHERE 
                dbo.[BvInterview].Id = i.Value AND [SurveySID] = @SurveyId";

            var parameters = new
            {
                Status = status,
                SurveyId = surveyId,
                Interviews = BvIntArrayTypeAdapter.CreateSqlParameter(interviewIds)
            };

            await connection.QueryAsync(sql, parameters);
        }
    }
}
