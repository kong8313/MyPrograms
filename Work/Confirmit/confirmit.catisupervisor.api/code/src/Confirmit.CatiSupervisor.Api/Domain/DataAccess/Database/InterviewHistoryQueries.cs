using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class InterviewHistoryQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public InterviewHistoryQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<InterviewHistory>> GetInterviewHistory(int companyId, int surveyId, int interviewId, int callCenterId)
        {
            var query = "EXEC BvSpCallHistory_List @InterviewId, @SurveyId, @CallCenterID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<InterviewHistory>(query,
                    new {InterviewId = interviewId, SurveyId = surveyId, CallCenterID = callCenterId});
            }
        }
    }
}
