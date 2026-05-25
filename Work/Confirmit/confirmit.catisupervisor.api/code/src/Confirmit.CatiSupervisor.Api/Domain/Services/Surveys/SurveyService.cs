using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.SurveyDesign.Model.SurveySettings;
using InboundSurveyBehavior = Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.InboundSurveyBehavior;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.Extensions.Logging;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.SurveyDesign.Model;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class SurveyService
    {
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly SurveysQueries _surveysQueries;
        private readonly SchedulingScriptService _schedulingScriptService;
        private readonly ActivityLogService _activityLogService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly AsyncOperationService _asyncOperationService;
        private readonly CatiDatabaseContext _context;
        private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;
        private readonly CallQueries _callQueries;
        private readonly ITimezoneService _timezoneService;
        private readonly SurveyOperationsService _surveyOperationsService;
        private readonly ILogger<SurveyService> _logger;
        private readonly IConfirmitSurveyClient _surveyClient;



        public SurveyService(
            ICallCentersProvider callCentersProvider,
            SurveysQueries surveysQueries,
            SchedulingScriptService schedulingScriptService,
            ActivityLogService activityLogService,
            IUserInfoProvider userInfoProvider,
            AsyncOperationService asyncOperationService,
            CatiDatabaseContext context,
            SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher,
            CallQueries callQueries,
            ITimezoneService timezoneService,
            SurveyOperationsService surveyOperationsService,
            ILogger<SurveyService> logger,
            IConfirmitSurveyClient surveyClient)
        {
            _callCentersProvider = callCentersProvider;
            _surveysQueries = surveysQueries;
            _schedulingScriptService = schedulingScriptService;
            _activityLogService = activityLogService;
            _userInfoProvider = userInfoProvider;
            _asyncOperationService = asyncOperationService;
            _context = context;
            _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
            _callQueries = callQueries;
            _timezoneService = timezoneService;
            _surveyOperationsService = surveyOperationsService;
            _logger = logger;
            _surveyClient = surveyClient;
        }

        private ApiException SurveyNotFoundError(string projectId) => new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

        public async Task<BvSurvey> TryGetSurveyForCallCenterAsync(string projectId, int callCenterId)
        {
            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenterId);
            if (survey == null)
                throw SurveyNotFoundError(projectId);
            return survey;
        }

        public async Task<BvSurvey> TryGetSurvey(int companyId, string projectId)
        {
            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
            if (survey == null)
                throw SurveyNotFoundError(projectId);
            return survey;
        }

        public async Task<string> ValidateSurveyAsync(UpdateSurvey data)
        {
            switch (data.InboundCallBehavior)
            {
                case InboundSurveyBehavior.CreateOnly:
                case InboundSurveyBehavior.MatchAndCreate:
                case InboundSurveyBehavior.MatchOnly:
                    break;
                default:
                    return $"Unexpected value '{data.InboundCallBehavior}' for '{nameof(data.InboundCallBehavior)}'";
            }

            if (await _schedulingScriptService.TryGetById(data.ScheduleId) == null)
                return $"Scheduling script with ID={data.ScheduleId} not exists";

            return null;
        }

        public string ValidateSurveyAsync(PatchSurvey data)
        {
            if (data.SurveyTarget != null)
            {
                if (data.SurveyTarget <= 0)
                {
                    return "Survey Target should be positive integer";
                }
            }

            if (data.ScheduleId != null)
            {
                var schedule = _context.BvSchedule.SingleOrDefault(x => x.ScheduleId == data.ScheduleId);
                if (schedule == null)
                    return $"No schedule with id={data.ScheduleId} found";
            }

            if (data.ExtendedStatusGroupId != null)
            {
                var stateGroup = _context.BvStateGroup.SingleOrDefault(x => x.Id == data.ExtendedStatusGroupId);
                if (stateGroup == null)
                    return $"No extended status group with id={data.ExtendedStatusGroupId} found";
            }

            if (data.CallDeliveryMode != null)
            {
                switch (data.CallDeliveryMode)
                {
                    case CallDeliveryMode.InOrder:
                    case CallDeliveryMode.Random:
                        break;
                    default:
                        return $"Unexpected value '{data.CallDeliveryMode}' for '{nameof(data.CallDeliveryMode)}'";
                }
            }

            if (data.SurveyComment != null)
            {
                if (data.SurveyComment.Length > 100)
                    return "Survey comment lenght exceeded 100 characters limit";
            }

            return null;
        }

        public async Task<BvSurvey> UpdateAsync(string projectId, UpdateSurvey data)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenter.Id);

            if (survey == null)
                return null;

            var evt = new UpdateSurveyEvent(survey.Sid, projectId, data);

            var scheduleChanged = survey.ScheduleId != data.ScheduleId;

            survey.ScheduleId = data.ScheduleId;
            survey.InboundCallBehavior = (byte)data.InboundCallBehavior;
            survey.InternalTransferType = (byte?)data.InternalTransferType ?? survey.InternalTransferType;
            survey.ExternalTransferType = (byte?)data.ExternalTransferType ?? survey.ExternalTransferType;

            var clusterQuotaChanged =
                survey.ClusteredQuotaName != data.ClusteredQuotaName ||
                survey.ClusteredQuotaThreshold != data.ClusteredQuotaThreshold;


            survey.ClusteredQuotaName = data.ClusteredQuotaName;
            survey.ClusteredQuotaThreshold = data.ClusteredQuotaThreshold;

            await _surveysQueries.UpdateAsync(_userInfoProvider.CompanyId, survey);

            if (clusterQuotaChanged)
            {
                await ApplyClusteredQuotaConfiguration(survey);
            }

            await _activityLogService.SaveAsync(evt);

            if (scheduleChanged)
            {
                _sqlTableUpdatedMessagePublisher.PublishBvScheduleParamUpdated(_userInfoProvider.CompanyId);
            }

            _sqlTableUpdatedMessagePublisher.PublishBvSurveyUpdated(_userInfoProvider.CompanyId);

            return survey;
        }

        public async Task<BvSurvey> UpdateSurveyDialingMode(string projectId, DialingModeData data)
        {
            var survey = await _surveysQueries.GetSurveyByProjectId(_userInfoProvider.CompanyId, projectId);

            if (survey == null)
                return null;

            var evt = new UpdateSurveyDialingModeEvent(survey.Sid, projectId, data);

            await UpdateSurveyMetadata(projectId, data.DialingMode);

            survey.DialMode = (byte)data.DialingMode;
            await _surveysQueries.UpdateAsync(_userInfoProvider.CompanyId, survey);

            await _activityLogService.SaveAsync(evt);

            _sqlTableUpdatedMessagePublisher.PublishBvSurveyUpdated(_userInfoProvider.CompanyId);

            return survey;
        }

        public async Task<BvSurvey> PatchAsync(string projectId, PatchSurvey data)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenter.Id);

            if (survey == null)
                return null;

            var evt = new UpdateSurveySettingsEvent(survey.Sid, projectId, data);
            var isNewScheduleId = data.ScheduleId != null && survey.ScheduleId != data.ScheduleId.Value;

            if (isNewScheduleId)
                survey.ScheduleId = data.ScheduleId.Value;

            if (data.ExtendedStatusGroupId != null)
                survey.StateGroupId = data.ExtendedStatusGroupId.Value;

            if (data.SurveyTarget != null || data.IsSurveyTargetChanged == true)
                survey.Target = data.SurveyTarget;

            if (data.CallGroupsEnabled != null)
                survey.SurveySchedulingMode = data.CallGroupsEnabled == true ? (short)SurveySchedulingMode.CallGroup : (short)SurveySchedulingMode.Normal;

            if (data.SurveyComment != null)
                survey.Comment = data.SurveyComment;

            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _surveysQueries.UpdateAsync(_userInfoProvider.CompanyId, survey);
                if (data.CallDeliveryMode != null)
                    await _surveysQueries.SetCallDeliveryMode(_userInfoProvider.CompanyId, survey.Sid, data.CallDeliveryMode == CallDeliveryMode.Random);

                if (isNewScheduleId)
                {
                    await ReassignShiftTypesIfNeeded(_userInfoProvider.CompanyId, survey);
                }
                transaction.Complete();
            }

            await _activityLogService.SaveAsync(evt);
            _sqlTableUpdatedMessagePublisher.PublishBvSurveyUpdated(_userInfoProvider.CompanyId);

            return survey;
        }

        private async Task ReassignShiftTypesIfNeeded(int companyId, BvSurvey survey)
        {
            try
            {
                var timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(_userInfoProvider.CompanyId);
                var callCenterId = (await _callCentersProvider.GetCurrent()).Id;
                var shiftTypesToChange =
                    await _callQueries.GetShiftTypesThatNeedChange(companyId, survey.ScheduleId, survey.Sid);

                foreach (var shiftToChange in shiftTypesToChange)
                {
                    var searchParams = new SearchParameterCollection(
                        new List<SearchParameter>()
                        {
                            new SearchParameter()
                            {
                                ColumnName = "ShiftType",
                                ColumnType = SearchColumnType.Text,
                                Operator = SearchOperator.Equal,
                                Value = shiftToChange.ShiftTypeCurrent
                            }
                        });
                    var filteredBatchParams =
                        new FilteredBatchParameters(survey.Sid, 0, timezoneId, CallStates.Scheduled, searchParams);

                    await _surveyOperationsService.ChangeShiftTypeOfCalls(survey, shiftToChange.ShiftTypeAnalogId ?? -1, filteredBatchParams,
                        _userInfoProvider.UserName, callCenterId, true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error has occured while trying to reassign shift types for survey \"{survey.Name}\" ({survey.Description}).");
            }
        }

        public async Task ApplyClusteredQuotaConfiguration(BvSurvey survey)
        {
            var title = $"Configure clustered quota for survey \"{survey.Name}\" ({survey.Description})";

            var parameters = new ConfigureClusteredQuotaParameters
            {
                SurveyId = survey.Sid,
                QuotaName = survey.ClusteredQuotaName,
                LiveThreshold = survey.ClusteredQuotaThreshold
            };

            await _asyncOperationService.Enqueue(title, false, parameters,
                AsyncOperationPriority.Normal, _userInfoProvider.UserName);
        }

        public async Task<List<BvSpUserSurveyListGetEntity>> GetRecentSurveys()
        {
            var callCenterId = 0;
            var assignedCallCenter = _context.BvSupervisorAssignment
                .FirstOrDefault(x => x.Name == _userInfoProvider.UserName);

            if (assignedCallCenter == null)
            {
                var defaultCallCenter = _context.BvCallCenter.FirstOrDefault(x => x.IsDefault);
                callCenterId = defaultCallCenter.Id;
            }
            else
            {
                if (assignedCallCenter.CallCenterId != null) callCenterId = (int)assignedCallCenter.CallCenterId;
            }

            var recentSurveys = await _surveysQueries.GetRecentSurveys(
                _userInfoProvider.CompanyId, _userInfoProvider.UserName, callCenterId);

            return recentSurveys.ToList();
        }

        public Task<BvSurvey> TryGet(string projectId)
        {
            return _context.BvSurvey.SingleOrDefaultAsync(x => x.Name == projectId);
        }

        public async Task<IQueryable<SurveysListItem>> GetSurveysList()
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            return _surveysQueries.GetSurveysList(_userInfoProvider.UserName, callCenter.Id);
        }

        public async Task<IEnumerable<SurveyBaseListItem>> GetBaseSurveyDataList(string[] projectIds)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var allSurveys = await _surveysQueries.GetBaseSurveyDataList(_userInfoProvider.CompanyId, _userInfoProvider.UserName, callCenter.Id);
            
            if (projectIds == null || projectIds.Length == 0)
                return allSurveys;
            
            var ordering = projectIds.Select((projectId, index) => (projectId, index)).ToDictionary(x => x.projectId, x => x.index);
            
            var surveys = allSurveys.Where(x => projectIds.AsEnumerable().Contains(x.ProjectId));
            return surveys.OrderBy(x => ordering[x.ProjectId]);
        }

        public async Task<SurveyWithAggregatedData> GetSurveyWithAggregatedData(int companyId, string userName, string projectId)
        {
            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
            if (survey == null)
                throw new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

            var callCenter = await _callCentersProvider.GetCurrent();
            var surveyData = await _surveysQueries.GetSurveyWithAggregatedData(companyId, projectId, callCenter.Id);

            await _surveysQueries.UpdateRecentSurveysList(companyId, userName, survey.Sid);

            return new SurveyWithAggregatedData(surveyData);
        }

        private async Task UpdateSurveyMetadata(string projectId, DialingMode dialingMode)
        {
            var projectInfo = await _surveyClient.GetSurveyInfo(projectId, CancellationToken.None);
            projectInfo.DialMode = (DialMode)dialingMode;

            await _surveyClient.PutSurveyInfo(projectId, projectInfo, CancellationToken.None);
        }
    }
}