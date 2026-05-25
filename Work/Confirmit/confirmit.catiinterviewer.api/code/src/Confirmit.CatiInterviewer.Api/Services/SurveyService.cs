using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyQueries _surveyQueries;
        private readonly IAuthoringService _authoringService;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly WebServiceRetryCaller _retryCaller;

        public SurveyService(ISurveyQueries surveyQueries,
            IAuthoringService authoringService,
            IMultimodeServiceFactory multimodeServiceFactory,
            WebServiceRetryCaller retryCaller)
        {
            _surveyQueries = surveyQueries;
            _authoringService = authoringService;
            _multimodeServiceFactory = multimodeServiceFactory;
            _retryCaller = retryCaller;
        }

        public async Task<SurveyInfo> GetAsync(int companyId, int surveyId)
        {
            var survey = await _surveyQueries.GetAsync(companyId, surveyId);

            return GetSurveyInfoAsync(survey);
        }

        public async Task<SurveyInfo> GetAsync(int companyId, string projectId)
        {
            var survey = await _surveyQueries.GetAsync(companyId, projectId);

            return GetSurveyInfoAsync(survey);
        }

        public async Task<IEnumerable<Survey>> GetSurveysListForInterviewer(int companyId, int personId)
        {
            return await _surveyQueries.GetOpenedSurveysForInterviewer(companyId, personId);
        }

        public async Task<int> GetSurveyIdByProjectIdAsync(int companyId, string projectId)
        {
            var survey = await _surveyQueries.GetAsync(companyId, projectId);
            return survey.Id;
        }

        public async Task<SurveyInfo> GetDefaultTelephonySurveyAsync(int companyId, int personId)
        {
            var surveys = await _surveyQueries.GetOpenedSurveysForInterviewer(companyId, personId);

            var defaultSurvey = surveys.FirstOrDefault(x => x.DialingMode == DialingMode.Automatic || x.DialingMode == DialingMode.Preview);

            return GetSurveyInfoAsync(defaultSurvey);
        }

        private SurveyInfo GetSurveyInfoAsync(Survey survey)
        {
            return survey == null ? null : ConvertToSurveyInfo(survey);
        }

        private static SurveyInfo ConvertToSurveyInfo(Survey survey)
        {
            var campaignId = ProjectIdToCampaignId(survey.ProjectId);

            return new SurveyInfo
            {
                Id = survey.Id,
                Name = survey.Name,
                StateGroupId = survey.StateGroupId,
                ProjectId = survey.ProjectId,
                AutoStartRecording = survey.AutoStartRecording,
                IsRespondentsDynamicCreationAllowed = survey.IsRespondentsDynamicCreationAllowed,
                DialingMode = survey.DialingMode,
                IsWholeInterviewRecordingEnabled = survey.IsWholeInterviewRecordingEnabled,
                CampaignId = campaignId,
                State = survey.State,
                InternalTransferType = survey.InternalTransferType,
                ExternalTransferType = survey.ExternalTransferType,
                ClusteredQuotaName = survey.ClusteredQuotaName,
                IsLiveMonitoringEnabled = survey.IsLiveMonitoringEnabled
            };
        }

        public static SurveysListItem ConvertFromSurveyToSurveysListItem(Survey survey)
        {
            return new SurveysListItem
            {
                ProjectId = survey.ProjectId,
                SurveyName = survey.Name,
                IsRespondentsDynamicCreationAllowed = survey.IsRespondentsDynamicCreationAllowed
            };
        }

        private static long ProjectIdToCampaignId(string projectId)
        {
            if ((!long.TryParse(projectId.Substring(1), out var result)) || (projectId[0] != 'p'))
            {
                throw new ArgumentException($"Project id '{projectId}' is incorrect");
            }

            return result;
        }

        public string CampaignIdToProjectId(long campaignId)
        {
            return "p" + campaignId;
        }

        public async Task SaveAlternativeNumberAsync(int companyId, int surveyId, string phoneNumber, int interviewId)
        {
            var service = _multimodeServiceFactory.CreateManagementService(companyId);

            await _retryCaller.CallAsync(async () =>
                   await service.SaveAlternativeNumberAsync(surveyId, interviewId, phoneNumber),
                nameof(service.SaveAlternativeNumberAsync));
        }

        public async Task<ExtendedStatusInfo> GetExtendedStatusAsync(int companyId, int stateGroupId, int extendedStatus)
        {
            return await _surveyQueries.GetExtendedStatusAsync(companyId, stateGroupId, extendedStatus);
        }
    }
}
