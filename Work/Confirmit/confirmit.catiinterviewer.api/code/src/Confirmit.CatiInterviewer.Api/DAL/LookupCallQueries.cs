using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class LookupCallQueries : ILookupCallQueries
    {
        private readonly ITimeService _timeService;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public LookupCallQueries(ITimeService timeService, ISqlConnectionProvider sqlConnectionProvider)
        {
            _timeService = timeService;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<LookupCall> LookupCallForAutomaticModeAsync(int companyId, int personId)
        {
            var query = "EXEC BvSpLookUpByPerson @PersonId, @Now";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<LookupCall>(query,
                    new {PersonId = personId, @Now = _timeService.GetUtcNow()});
            }
        }

        public async Task<LookupCall> LookupCallForSurveyAssignmentModeAsync(int companyId,
            int personId, int surveyId)
        {
            var query = "EXEC BvSpLookUpByPerson_ForAssignmentMode @SurveyId, @PersonId, @Now";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<LookupCall>(query,
                    new {SurveyId = surveyId, PersonId = personId, @Now = _timeService.GetUtcNow()});
            }
        }
        
        public async Task<LookupCall> LookupCallForSurveyAssignmentModeClusteredAsync(int companyId,
            int personId, int surveyId)
        {
            var query = "EXEC BvSpLookUpByPerson_ForAssignmentModeClustered @SurveyId, @PersonId, @Now";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<LookupCall>(query,
                    new {SurveyId = surveyId, PersonId = personId, @Now = _timeService.GetUtcNow()});
            }
        }
        
        public async Task<LookupCall> LookupCallForManualModeAsync(int companyId, int personId, int surveyId, int interviewId)
        {
            var query = "EXEC BvSpLookUpByPerson_ForManualMode @SurveyId, @InterviewId, @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<LookupCall>(query,
                    new
                    {
                        SurveyId = surveyId, InterviewId = interviewId, PersonId = personId
                    });
            }
        }
    }
}
