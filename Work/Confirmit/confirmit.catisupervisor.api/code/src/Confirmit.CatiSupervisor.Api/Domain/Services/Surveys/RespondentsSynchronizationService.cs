using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class RespondentsSynchronizationService
    {
        private readonly IRespondentsQueries _respondentsQueries;
        private readonly SurveyService _surveyService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly AsyncOperationService _asyncOperationService;

        public RespondentsSynchronizationService(IRespondentsQueries respondentsQueries, SurveyService surveyService, IUserInfoProvider userInfoProvider, AsyncOperationService asyncOperationService)
        {
            _respondentsQueries = respondentsQueries;
            _surveyService = surveyService;
            _userInfoProvider = userInfoProvider;
            _asyncOperationService = asyncOperationService;
        }

        public async Task<RespondentsSynchronizationState> GetSynchronizationStatus(string projectId)
        {
            var respondents = await _respondentsQueries.GetRespondentsNumber(projectId);
            var interviews = await _respondentsQueries.GetCatiInterviewsNumber(projectId);

            return new RespondentsSynchronizationState() { RespondentsNumber = respondents, InterviewsNumber = interviews };
        }

        public async Task<BvAsyncOperationQueue> SynchronizeRespondents(string projectId)
        {
            var survey = await _surveyService.TryGet(projectId);

            var asyncOperation = await EnqueueRespondentsSynchronization(survey);

            return asyncOperation;
        }

        private async Task<BvAsyncOperationQueue> EnqueueRespondentsSynchronization(BvSurvey survey)
        {
            var title = $"Synchronize respondents for survey \"{survey.Name}\" ({survey.Description})";

            var parameters = new SynchronizeRespondentsParameters
            {
                SurveyId = survey.Sid
            };

            return await _asyncOperationService.Enqueue(title, false, parameters,
                AsyncOperationPriority.Normal, _userInfoProvider.UserName);
        }
    }
}
