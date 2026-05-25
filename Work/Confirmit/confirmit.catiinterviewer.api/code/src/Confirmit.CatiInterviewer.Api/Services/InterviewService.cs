using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.Extensions.Logging;
using MultimideManagmentService;
using CallInfo = Confirmit.CatiInterviewer.WorkflowEngine.Models.CallInfo;
using CallOutcome = Confirmit.NetCore.Cati.Framework.Common.CallOutcome;
using OperationType = MultimideManagmentService.OperationType;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class InterviewService : IInterviewService
    {
        private readonly ILookupCallQueries _lookupCallQueries;
        private readonly ICallQueries _callQueries;
        private readonly IInterviewQueries _interviewQueries;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly IAuthoringService _authoringService;
        private readonly ISurveyLinksService _surveyLinksService;
        private readonly IRespondentsService _respondentsService;
        private readonly ISurveyService _surveyService;
        private readonly IRecordingService _recordingService;
        private readonly IPersonQueries _personQueries;
        private readonly ITimezoneService _timezoneService;
        private readonly IActiveDialQueries _activeDialQueries;
        private readonly WebServiceRetryCaller _retryCaller;
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IQuotaClusteringQueries _quotaClusteringQueries;
        private readonly IBlacklistQueries _blacklistQueries;
        private readonly ILanguageService _languageService;
        private readonly IToggleSettingsProvider _toggleSettingsProvider;
        private readonly ILogger<InterviewService> _logger;

        public InterviewService(ILookupCallQueries lookupCallQueries,
            ICallQueries callQueries,
            IInterviewQueries interviewQueries,
            IMultimodeServiceFactory multimodeServiceFactory,
            IAuthoringService authoringService,
            ISurveyLinksService surveyLinksService,
            IRespondentsService respondentsService,
            ISurveyService surveyService,
            IRecordingService recordingService,
            IPersonQueries personQueries,
            ITimezoneService timezoneService,
            IActiveDialQueries activeDialQueries,
            WebServiceRetryCaller retryCaller,
            ISystemSettingsCache systemSettingsCache,
            IQuotaClusteringQueries quotaClusteringQueries, 
            IBlacklistQueries blacklistQueries, 
            ILanguageService languageService, 
            ILogger<InterviewService> logger, 
            IToggleSettingsProvider toggleSettingsProvider)
        {
            _lookupCallQueries = lookupCallQueries;
            _callQueries = callQueries;
            _interviewQueries = interviewQueries;
            _multimodeServiceFactory = multimodeServiceFactory;
            _authoringService = authoringService;
            _surveyLinksService = surveyLinksService;
            _respondentsService = respondentsService;
            _surveyService = surveyService;
            _recordingService = recordingService;
            _personQueries = personQueries;
            _timezoneService = timezoneService;
            _activeDialQueries = activeDialQueries;
            _retryCaller = retryCaller;
            _systemSettingsCache = systemSettingsCache;
            _quotaClusteringQueries = quotaClusteringQueries;
            _blacklistQueries = blacklistQueries;
            _languageService = languageService;
            _logger = logger;
            _toggleSettingsProvider = toggleSettingsProvider;
        }

        public async Task<CallInfo> GetCallAsync(int companyId, int surveyId, int interviewId)
        {
            return await _callQueries.GetAsync(companyId, surveyId, interviewId);
        }

        public async Task<CallInfo> GetCallAsync(int companyId, int callId)
        {
            using (new ExecutionTimeLogger())
            {
                return await _callQueries.GetCallInfo(companyId, callId);
            }
        }

        public async Task<(bool isLock, CallInfo call)> GetCallWithTryLock(int companyId, int callId, CallLockMode lockMode, CallMode callMode)
        {
            using (new ExecutionTimeLogger())
            {
                var call = await _callQueries.GetCallInfo(companyId, callId);
                if (call == null || call.CallState == CallState.ToBeDeleted)
                    return (false, null);
                var callWithLock = await _callQueries.GetCallWithTryLock(companyId, call.SurveyId, call.InterviewId, lockMode, callMode);
                // CATI-5422 GetCallWithTryLock returns ShiftZoneId but we expect ShiftTypeId here
                if (callWithLock.call != null)
                {
                    callWithLock.call.ShiftId = call.ShiftId;
                }

                return callWithLock;
            }
        }

        public async Task<InterviewInfo> GetInterviewAsync(int companyId, int surveyId, int interviewId)
        {
            var interview = await _interviewQueries.GetAsync(companyId, surveyId, interviewId);

            return interview;
        }

        public async Task<LookupCallInfo> LookupAsync(int companyId, int personId, LookupInterviewSettings settings)
        {
            using (new ExecutionTimeLogger())
            {
                switch (settings.TaskChoice)
                {
                    case TaskChoiceMode.Automatic:
                        return await _lookupCallQueries.LookupCallForAutomaticModeAsync(companyId, personId);

                    case TaskChoiceMode.SurveyAssignment:
                        return await LookupCallForSurveyAssignmentModeAsync(companyId, personId, settings);

                    case TaskChoiceMode.Manual:
                        return await LookupCallForManualModeAsync(companyId, personId, settings);

                    default:
                        throw new Exception($"Unknown task choice: {settings.TaskChoice}");
                }
            }
        }

        private async Task<LookupCallInfo> LookupCallForSurveyAssignmentModeAsync(int companyId, int personId,
            LookupInterviewSettings settings)
        {
            if (IsQuotaClusteringEnabledForCompany(companyId) && settings.QuotaClusteringEnabled)
            {
                return await LookupCallForSurveyAssignmentModeClusteredAsync(companyId, personId, settings);
            }
            else
            {
                return await _lookupCallQueries.LookupCallForSurveyAssignmentModeAsync(companyId, personId, settings.SurveyId);
            }
        }

        private async Task<LookupCallInfo> LookupCallForSurveyAssignmentModeClusteredAsync(int companyId, int personId,
            LookupInterviewSettings settings)
        {
            const int lookupAttempts = 3;

            for (int i = 0; i < lookupAttempts; i++)
            {
                var result = await _lookupCallQueries.LookupCallForSurveyAssignmentModeClusteredAsync(companyId, personId, settings.SurveyId);

                if (result == null)
                    return null;

                var isIncremented = await _quotaClusteringQueries.IncrementLiveInterviewsCountForQuotaCell(companyId, result.SurveyId, result.CallId, false);

                if (isIncremented)
                {
                    return result;
                }

                await ReleaseCall(companyId, result.SurveyId, result.InterviewId);
            }

            return null;
        }

        private async Task<LookupCallInfo> LookupCallForManualModeAsync(int companyId, int personId, LookupInterviewSettings settings)
        {
            var lookupCallInfo = await _lookupCallQueries.LookupCallForManualModeAsync(companyId, personId, settings.SurveyId,
                settings.InterviewId);

            if (lookupCallInfo != null && IsQuotaClusteringEnabledForCompany(companyId) && settings.QuotaClusteringEnabled)
            {
                await _quotaClusteringQueries.IncrementLiveInterviewsCountForQuotaCell(companyId, lookupCallInfo.SurveyId,
                    lookupCallInfo.CallId, true);
            }

            return lookupCallInfo;
        }

        public OperationType ConvertCompleteInterviewOperationType2OperationType(CompleteInterviewOperationType type)
        {
            switch (type)
            {
                case CompleteInterviewOperationType.Interview:
                    return OperationType.Interview;
                case CompleteInterviewOperationType.NotConnectedCall:
                    return OperationType.NotConnectedCall;
                default:
                    throw new Exception($"Unexpected type={type}");
            }
        }

        public async Task<int> IncrementCallAttemptCount(SurveyInfo survey, InterviewInfo interview)
        {
            using (new ExecutionTimeLogger(nameof(_interviewQueries.IncrementCallAttemptCount)))
            {
                return await _interviewQueries.IncrementCallAttemptCount(survey.ProjectId, interview.InterviewId);
            }
        }

        public async Task<int> GetCallAttemptCount(string projectId, int interviewId)
        {
            return await _interviewQueries.GetCallAttemptCount(projectId, interviewId);
        }

        public async Task CompleteInterviewAsync(int companyId, SurveyInfo survey, InterviewInfo interview, CompleteInterviewParameters parameters)
        {
            var service = _multimodeServiceFactory.CreateManagementService(companyId);

            using (new ExecutionTimeLogger(nameof(service.ScheduleInterviewAsync)))
            {
                await _retryCaller.CallAsync(async () =>
                    await service.ScheduleInterviewAsync(new SchedulingScriptExecutionParameters() {
                        SurveySid = interview.SurveyId,
                        InterviewId = interview.InterviewId,
                        OperationType = ConvertCompleteInterviewOperationType2OperationType(parameters.OperationType),
                        ITS = parameters.ITS,
                        LastCallPersonId = parameters.LastCallPersonId,
                        CliNumber = parameters.CliNumber,
                        DdiNumber = parameters.DdiNumber,
                        CallCenterId = parameters.CallCenterId,
                        LinkedInterviewSessionId = parameters.LinkedInterviewSessionId,
                        TimeCallDelivered = parameters.CallDeliveryTime,
                        WaitingTime = parameters.WaitingTime.GetIntTotalSeconds(),
                        ConnectedTime = parameters.ConnectedTime.GetIntTotalSeconds(),
                        PreviewTime = parameters.PreviewTime.GetIntTotalSeconds(),
                        WrapTime = parameters.WrapTime.GetIntTotalSeconds(),
                        InterviewDurationTime = parameters.InterviewingTime.GetIntTotalSeconds(),
                        OpenEndReviewDurationTime = parameters.OpenEndReviewingTime.GetIntTotalSeconds(),
                        ConfirmitDuration = 0,
                        IsLogToHistory = false,
                        CallAttemptNumber = parameters.CallAttemptNumber,
                        DialingAttempts = parameters.DialHistories.Select(x => new CatiDialingAttempt() {
                            DialId = x.DialId,
                            StartTime = x.StartTime,
                            FinishTime = x.FinishTime,
                            DialerCallerId = x.DialerCallerId,
                            TelephoneNumber = x.TelephoneNumber,
                            RingTime = x.RingTime,
                            CallOutcomeMetadata = x.CallOutcomeMetadata,
                            DialerCallOutcome = (int?)x.DialerCallOutcome
                        }).ToArray()
                    }), nameof(service.ScheduleInterviewAsync));
            }
        }

        private async Task<string> GetInterviewUrl(string projectId, int? languageId, int? respondentId, string respondentSid,
            int? catiInterviewerId, int companyId, bool isEnforceCatiHostnameEnabled)
        {
            using (new ExecutionTimeLogger())
            {
                return await _surveyLinksService.GetInterviewUrl(projectId, languageId, respondentId, respondentSid, catiInterviewerId, companyId, isEnforceCatiHostnameEnabled);
            }
        }

        public async Task<IEnumerable<InterviewHistoryEntry>> GetRedoMenuItems(int personId, string projectId, int interviewLanguageId, string interviewSid, int interviewId, string domain, int companyId, bool isEnforceCatiHostnameEnabled)
        {
            var interviewUrl = await GetInterviewUrl(projectId, interviewLanguageId,
                interviewId, interviewSid,
                personId, companyId, isEnforceCatiHostnameEnabled);

            return await _authoringService.GetInterviewHistoryWithValidBackTo(projectId,
                new Uri(interviewUrl).Query, interviewLanguageId, isEnforceCatiHostnameEnabled ? null : domain);
        }

        private async Task<LanguageInfo> GetLanguageForInterview(string projectId, int respondentId, int? preferredLanguageId, List<LanguageInfo> surveyLanguages, int companyId)
        {
            using (new ExecutionTimeLogger())
            {
                var result = await _respondentsService.GetRespondentLanguageValue(companyId, projectId, respondentId);
                var respondentLanguageId = int.TryParse(result, out var value) ? value : (int?)null;

                return surveyLanguages.FirstOrDefault(x => x.Id == respondentLanguageId) ??
                       surveyLanguages.FirstOrDefault(x => x.Id == preferredLanguageId) ??
                       surveyLanguages.FirstOrDefault(x => x.IsDefault) ??
                       surveyLanguages.First();
            }
        }

        public async Task<int?> CreateNewInterview(int companyId, string projectId, PersonInfo person)
        {
            var respondent = new Respondent
            {
                Id = 0,
                Values = new Dictionary<string, object>(),
                Links = new Dictionary<string, string>()
            };
            respondent.Values.Add("TelephoneNumber", null);
            respondent.Values.Add("DialType", (int)person.DialType);
            
            var respondentId = await _respondentsService.AddRespondent(projectId, respondent);
            if (respondentId == null)
            {
                return null;
            }

            var managementService = _multimodeServiceFactory.CreateManagementService(companyId);
            await managementService.AddRespondentFromConsoleAsync(projectId, respondentId.Value, person.Id);

            return respondentId;
        }

        public async Task<LookupInterviewInfo> GetLookupInterview(int companyId, CallInfo call, CallOutcome callOutcome)
        {
            using (new ExecutionTimeLogger())
            {
                var survey = await _surveyService.GetAsync(companyId, call.SurveyId);
                var interview = await GetInterviewAsync(companyId, survey.Id, call.InterviewId);
                ActiveDial activeDial;
                if (_toggleSettingsProvider.BvSvyScheduleDeadlockReduction(companyId))
                {
                    activeDial = await _activeDialQueries.TryGetByCallId(companyId, call.Id);
                }
                else
                {
                    activeDial = call.ActiveDialId != 0
                        ? await _activeDialQueries.TryGetById(companyId, call.ActiveDialId)
                        : null;
                }

              

                return new LookupInterviewInfo(survey, interview, call, activeDial, callOutcome);
            }
        }

        public async Task<DeliveredInterviewInfo> GetDeliveredInterview(int companyId, int personId, LookupInterviewInfo lookup, bool hasAudio, int? preferredLanguageId, bool isEnforceCatiHostnameEnabled)
        {
            List<LanguageInfo> surveyLanguages;
            try
            {
                surveyLanguages = await _languageService.GetSurveyLanguages(companyId, lookup.Survey.ProjectId);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "GetSurveyLanguages exception");
                surveyLanguages = (await _authoringService.GetSurveyLanguages(companyId, lookup.Survey.ProjectId)).ToList();
            }
            var language = await GetLanguageForInterview(lookup.Survey.ProjectId, lookup.Interview.InterviewId,
                preferredLanguageId, surveyLanguages, companyId);

            var interviewUrl = await GetInterviewUrl(lookup.Survey.ProjectId,
                language.Id, lookup.Interview.InterviewId, lookup.Interview.SID,
                personId, companyId, isEnforceCatiHostnameEnabled);

            var person = await _personQueries.TryGetByIdAsync(companyId, personId);

            var recordingId =
                await _recordingService.CreateRecordingRecord(person, lookup.Call, lookup.Interview, hasAudio);

            var timezoneId = lookup.Interview.TimezoneId == 0
                ? await _timezoneService.GetDefaultCallCenterTimezoneId(companyId)
                : lookup.Interview.TimezoneId;
            TimeZoneInfo timeZoneInfo;
            try
            {
                timeZoneInfo = await _timezoneService.GetTimezoneInfo(companyId, timezoneId);
            }
            // If timezone is set but not valid -> try with default timezone
            catch (ArgumentException)
            {
                timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
                timeZoneInfo = await _timezoneService.GetTimezoneInfo(companyId, timezoneId);
            }
            var bias = await _timezoneService.GetDifferenceFromUtc(companyId, timezoneId);
            var respondentTimezoneInfo = new RespondentTimezoneInfo()
            { Id = timezoneId, Bias = bias, Name = timeZoneInfo.DisplayName };

            return new DeliveredInterviewInfo(lookup.Survey, lookup.Call, lookup.Interview, lookup.ActiveDial,
                respondentTimezoneInfo, interviewUrl, language, recordingId, lookup.CallOutcome, surveyLanguages);
        }

        public async Task ReleaseCall(int companyId, int surveyId, int interviewId)
        {
            await _callQueries.ReleaseCall(companyId, surveyId, interviewId);
        }

        public async Task<int> GetNextLinkedInterviewSessionId(int companyId)
        {
            using (new ExecutionTimeLogger())
            {
                return await _interviewQueries.GetNextLinkedInterviewSessionId(companyId);
            }
        }

        public async Task TransferCallAsync(int companyId, CallCenterInfo callCenter, SurveyInfo survey, CallInfo call, ActiveDial dial, CallState state, PersonGroupInfo group)
        {
            var extendedStatusInfo = await _surveyService.GetExtendedStatusAsync(companyId, survey.StateGroupId, (int)CallOutcome.InternalTransfer);

            call.Priority = extendedStatusInfo.Priority;
            call.ActiveDialId = dial.Id;
            call.ShiftId = (int)CallShiftType.None;
            call.CallState = state;
            call.TimeInShift = new System.DateTime(1899, 12, 30, 0, 0, 0);//setting to NOW
            
            if (group != null)
            {
                call.ResourceType = CallExplicitType.PersonOrPersonGroup;
                call.Resource = group.Id;
            }
            else
            {
                call.ResourceType = CallExplicitType.Survey;
            }

            var fcdBehaviorAlgorithm = _systemSettingsCache.Get("FCD.BehaviorType", companyId, int.Parse);
            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);

            await _callQueries.AddCallAsync(companyId, callCenter, call, (int)CallOutcome.InternalTransfer, NetCore.Cati.Framework.Common.OperationType.InternalTransfer, fcdBehaviorAlgorithm);
            await _retryCaller.CallAsync(
                async () => await supervisorService.ForceCallDeliveryAsync(),
                nameof(supervisorService.ForceCallDeliveryAsync));
        }

        public async Task TransferCancel(int companyId, CallCenterInfo callCenter, CallInfo call, ActiveDial dial)
        {
            call.ActiveDialId = dial.Id;
            var fcdBehaviorAlgorithm = _systemSettingsCache.Get("FCD.BehaviorType", companyId, int.Parse);
            await _callQueries.AddCallAsync(companyId, callCenter, call, (int)CallOutcome.CanceledTransfer, NetCore.Cati.Framework.Common.OperationType.InternalTransfer, fcdBehaviorAlgorithm);
        }
        
        public async Task TransferComplete(int companyId, CallCenterInfo callCenter, CallInfo call, ActiveDial dial)
        {
            call.ActiveDialId = dial.Id;
            var fcdBehaviorAlgorithm = _systemSettingsCache.Get("FCD.BehaviorType", companyId, int.Parse);
            await _callQueries.AddCallAsync(companyId, callCenter, call, (int)CallOutcome.InternalTransfer, NetCore.Cati.Framework.Common.OperationType.InternalTransfer, fcdBehaviorAlgorithm);
        }

        public async Task<bool> IsBlackListEnabledAndTelephoneNumberInBlacklist(int companyId, int surveyId, int interviewId, string telephoneNumber = null)
        {
            using (new ExecutionTimeLogger("IsInBlacklist"))
            {
                var isBlacklistEnabled = await _blacklistQueries.IsBlacklistEnabled(companyId, surveyId);
                if (isBlacklistEnabled)
                {
                    if (telephoneNumber != null)
                    {
                        return await _blacklistQueries.IsTelephoneNumberInBlacklist(companyId, telephoneNumber);
                    }
                    return await _blacklistQueries.IsTelephoneNumberInBlacklist(companyId, surveyId, interviewId);
                }

                return false;
            }
        }

        public Task SetInterviewStatusToBlackList(int companyId, int surveyId, int interviewId)
        {
            return _interviewQueries.SetInterviewStatusToBlacklist(companyId, surveyId, interviewId);
        }

        public Task SetCallStateAsToBeDeleted(int companyId, int surveyId, int interviewId)
        {
            return _interviewQueries.SetCallStateAsToBeDeleted(companyId, surveyId, interviewId);
        }

        public async Task<int?> GetItsFromSurvey(string projectId, int interviewId)
        {
            var (its, status) = await _interviewQueries.GetItsAndStatusFromSurvey(projectId, interviewId);

            return its ?? GetItsFromStatus(status);
        }
        
        public async Task<(int?, string)> GetItsAndStatusFromSurvey(string projectId, int interviewId)
        {
            return  await _interviewQueries.GetItsAndStatusFromSurvey(projectId, interviewId);
        }

        private static int? GetItsFromStatus(string status)
        {
            if (status == null)
            {
                return null;
            }

            if (status.Equals("complete", StringComparison.OrdinalIgnoreCase))
                return (int)CallOutcome.Completed;
            
            if (status.Equals("screened", StringComparison.OrdinalIgnoreCase))
                return (int)CallOutcome.Screened;
            
            if (status.Equals("quotafull", StringComparison.OrdinalIgnoreCase))
                return (int)CallOutcome.QuotaFail;
            
            return null;
        }

        private bool IsQuotaClusteringEnabledForCompany(int companyId)
        {
            return _systemSettingsCache.Get("QuotaClustering.Enabled", companyId, bool.Parse);
        }
    }
}
