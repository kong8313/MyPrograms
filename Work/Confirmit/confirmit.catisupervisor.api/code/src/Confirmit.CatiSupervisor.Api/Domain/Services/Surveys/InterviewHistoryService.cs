using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class InterviewHistoryService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly SurveysQueries _surveysQueries;
        private readonly InterviewHistoryQueries _interviewHistoryQueries;

        public InterviewHistoryService(IUserInfoProvider userInfoProvider,
            ICallCentersProvider callCentersProvider,
            SurveysQueries surveysQueries,
            InterviewHistoryQueries interviewHistoryQueries)
        {
            _userInfoProvider = userInfoProvider;
            _callCentersProvider = callCentersProvider;
            _surveysQueries = surveysQueries;
            _interviewHistoryQueries = interviewHistoryQueries;
        }

        public async Task<IEnumerable<InterviewHistory>> GetInterviewHistory(string projectId, int interviewId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var callCenter = await _callCentersProvider.GetCurrent();
            var surveyId = await _surveysQueries.GetSurveyIdByProjectId(companyId, projectId);

            return await _interviewHistoryQueries.GetInterviewHistory(companyId, surveyId, interviewId, callCenter.Id);
        }
    }
}
