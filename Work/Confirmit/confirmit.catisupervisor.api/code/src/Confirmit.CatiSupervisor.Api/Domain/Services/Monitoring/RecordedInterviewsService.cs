using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.Contracts;
using Confirmit.CATI.Monitoring.Common.StateData;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using MonitoringEvent = Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring.MonitoringEvent;
using Confirmit.NetCore.SurveyDesign.Sdk;
using System.Threading;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Encryption;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.SurveyDesign.Model.Extensions;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public class RecordedInterviewsService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly RecordedInterviewsQueries _recordedInterviewsQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly CompanyInfoQueries _companyInfoQueries;
        private readonly ICatiServerNameProvider _catiServerNameProvider;
        private readonly IMachineKeyEncryptor _encryptor;
        private readonly ISupervisorService _supervisorService;
        private readonly ILogger<RecordedInterviewsService> _logger;
        private readonly SystemSettingsProvider _systemSettingsProvider;
        private readonly IConfirmitSurveyClient _surveyClient;
        private readonly ActivityLogService _activityLogService;
        private readonly SurveysQueries _surveysQueries;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly ITimezoneService _timezoneService;

        public RecordedInterviewsService(
            IUserInfoProvider userInfoProvider,
            RecordedInterviewsQueries recordedInterviewsQueries,
            InterviewersQueries interviewersQueries,
            CompanyInfoQueries companyInfoQueries,
            ICatiServerNameProvider catiServerNameProvider,
            IMachineKeyEncryptor encryptor,
            ISupervisorService supervisorService,
            ILogger<RecordedInterviewsService> logger,
            SystemSettingsProvider systemSettingsProvider,
            IConfirmitSurveyClient surveyClient,
            ActivityLogService activityLogService,
            SurveysQueries surveysQueries, 
            ICallCentersProvider callCentersProvider, 
            ITimezoneService timezoneService)
        {
            _userInfoProvider = userInfoProvider;
            _recordedInterviewsQueries = recordedInterviewsQueries;
            _interviewersQueries = interviewersQueries;
            _companyInfoQueries = companyInfoQueries;
            _catiServerNameProvider = catiServerNameProvider;
            _encryptor = encryptor;
            _supervisorService = supervisorService;
            _logger = logger;
            _systemSettingsProvider = systemSettingsProvider;
            _surveyClient = surveyClient;
            _activityLogService = activityLogService;
            _surveysQueries = surveysQueries;
            _callCentersProvider = callCentersProvider;
            _timezoneService = timezoneService;
        }

        public async Task<List<DeferredRecordInfo>> GetDeferredRecordInfo(int companyId, string projectId, int interviewId,
            string initialQuestion, bool withEncryptedData)
        {
            var result = new List<DeferredRecordInfo>();
            var surveySid = await _surveysQueries.GetSurveyIdByProjectId(companyId, projectId);

            var records =
                await _recordedInterviewsQueries.GetRecordingDataByInterviewId(companyId, surveySid, interviewId);

            foreach (var selectedRecord in records.Where(x => x.EventsFile != null))
            {
                var events = new StateEventInfoDepacker(_logger, selectedRecord.EventsFile).DeserializeEvents();

                if (!QuestionExists(initialQuestion, events))
                {
                    continue;
                }

                var serverName = _catiServerNameProvider.Get();
                var person = await _interviewersQueries.GetByIdAsync(selectedRecord.PersonSid);

                var monitoringLaunchInfo  = withEncryptedData ? GetMonitoringLaunchInfo(
                    selectedRecord.Id,
                    selectedRecord.TimeStamp,
                    companyId,
                    serverName,
                    await _companyInfoQueries.GetCompanyAlias(companyId),
                    selectedRecord.PersonSid,
                    person != null ? person.Name : string.Empty,
                    projectId,
                    _userInfoProvider.UserName,
                    LaunchFileType.DeferredMonitoring,
                    initialQuestion) : null;

                var callCenter = await _callCentersProvider.GetCurrent();
                var timezoneId = callCenter.LocalTimezoneId;

                result.Add(new DeferredRecordInfo
                {
                    RecordId = selectedRecord.Id,
                    Timestamp = await _timezoneService.ConvertTimeFromUtc(companyId, timezoneId, selectedRecord.TimeStamp),
                    Interviewer = person != null ? person.Name : string.Empty,
                    LastEvent = await _timezoneService.ConvertTimeFromUtc(companyId, timezoneId, events.Last().TimeStamp),
                    FirstEvent = await _timezoneService.ConvertTimeFromUtc(companyId, timezoneId, events.First().TimeStamp),
                    HasAudio = selectedRecord.HasAudio,
                    TelephoneNumber = selectedRecord.TelephoneNumber,
                    RespondentName = selectedRecord.RespondentName,
                    EncryptedData = monitoringLaunchInfo?.EncryptedData,
                    CompanyId = companyId,
                    ServerName = serverName,
                    InterviewDuration = selectedRecord.InterviewDuration
                });
            }

            return result;
        }

        public async Task<IQueryable<RecordedInterview>> GetRecordedInterviews()
        {
            var userCallCenters = await _callCentersProvider.GetCallCentersForCurrentUser();
            int? callCenterId = null;
            
            // If user has access to more than 1 call center, he should see all recordings
            if (userCallCenters.Count < 2) {
                callCenterId = userCallCenters.FirstOrDefault()?.Id; 
            }

            return _recordedInterviewsQueries.GetRecordedInterviews(_userInfoProvider.UserName, _userInfoProvider.IsCatiAdmin, callCenterId);
        }
        
        public async Task<RecordedInterviewDTO> GetRecordedInterviewEvents(int recordId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var result = new RecordedInterviewDTO();
            var recordedInterview = await _recordedInterviewsQueries.GetDeferredMonitoringEvents(companyId, recordId);
            var events = new StateEventInfoDepacker(_logger, recordedInterview.EventsFile).GetAllEvents();
            //skip MonitoringInitialMessage and AudioStartMessage in deferred mode playing
            events = events.Where(x =>
                x.MessageType != (int)MonitoringMessageTypes.MonitoringInitialMessage && x.MessageType != (int)MonitoringMessageTypes.AudioStartMessage).ToList();

            var audioEvents = await GetStartAudioEvents(recordId, recordedInterview.ClientTimeUtc - recordedInterview.ServerTimeUtc);
            events.AddRange(audioEvents);
            result.MonitoringEvents = events.OrderBy(x => x.TimeStamp).ToList();

            var recordData = await _recordedInterviewsQueries.GetRecordingDataByRecordId(companyId, recordId);

            result.Comment = recordData.Comment;
            result.InterviewerName = recordData.InterviewerName;
            result.IsRetained = recordData.IsRetained;

            return result;
        }

        public async Task<RetentionStatusChangeResult> ChangeRecordedInterviewRetentionStatus(int recordId, string comment, bool isMarkedForRetention)
        {
            var companyId = _userInfoProvider.CompanyId;
            var existingRecord = await _recordedInterviewsQueries.GetRecordingRetainedStatusWithProjectId(companyId, recordId);
            if (existingRecord == null)
            {
                return RetentionStatusChangeResult.NotFound;
            }

            if (!existingRecord.IsRetained && isMarkedForRetention)
            {
                var numberOfAlreadySavedRecordings = await GetRetainedRecordedInterviewsNumber();
                if (_systemSettingsProvider.RecordedInterviewsMaxSaved <= numberOfAlreadySavedRecordings)
                {
                    return RetentionStatusChangeResult.NotAllowed;
                }
            }

            await _recordedInterviewsQueries.ChangeRecordedInterviewRetentionStatus(companyId, recordId, comment, isMarkedForRetention);
            // If IsRetained status changed need to update Keyword for survey archiving
            if (existingRecord.IsRetained != isMarkedForRetention)
            {
                await ChangeSurveyKeyword(isMarkedForRetention, companyId, existingRecord.ProjectId, existingRecord.SurveySID);
            }

            await SaveActivityEvent(companyId, recordId, existingRecord, isMarkedForRetention, comment);

            return RetentionStatusChangeResult.Success;
        }

        public async Task<int> GetRetainedRecordedInterviewsNumber()
        {
            var companyId = _userInfoProvider.CompanyId;
            return await _recordedInterviewsQueries.GetNumberOfRetainedRecordings(companyId);
        }
        
        public async Task<string> GetProjectIdByRecordingId(int recordId)
        {
            var companyId = _userInfoProvider.CompanyId;
            return await _recordedInterviewsQueries.GetProjectIdByRecordingId(companyId, recordId);
        }

        private async Task SaveActivityEvent(int companyId, int recordId, RecordingRetainedStatus existingRecord, bool isMarkedForRetention, string comment)
        {
            if (existingRecord.IsRetained != isMarkedForRetention)
            {
                if (isMarkedForRetention)
                {
                    var activityEvent = new RecordingInterviewRetentionStatusAddEvent(companyId, recordId, comment, existingRecord);
                    await _activityLogService.SaveAsync(activityEvent);
                }
                else
                {
                    var activityEvent = new RecordingInterviewRetentionStatusRemoveEvent(companyId, recordId, existingRecord);
                    await _activityLogService.SaveAsync(activityEvent);
                }
            }
            else
            {
                var activityEvent = new RecordingInterviewRetentionStatusCommentChangeEvent(companyId, recordId, comment, existingRecord);
                await _activityLogService.SaveAsync(activityEvent);
            }
        }

        private MonitoringLaunchInfo GetMonitoringLaunchInfo(
            long recordId,
            DateTime timeStamp,
            int companyId,
            string serverName,
            string companyAlias,
            int personId,
            string personName,
            string projectId,
            string supervisorName,
            LaunchFileType launchType,
            string initialQuestion)
        {
            var identityInfo = new MonitoringIdentityInfo
            {
                CompanyId = companyId,
                ServerName = serverName,
                CompanyAlias = companyAlias,
                InterviewerId = personId,
                InterviewerName = personName,
                SurveyId = projectId,
                RecordId = recordId,
                TimeStamp = timeStamp,
                MonitoringSessionId = recordId,
                SupervisorName = supervisorName,
                LaunchType = launchType,
                CreationUtcTime = DateTime.UtcNow,
                InitialQuestion = initialQuestion
            };

            var encryptedData = EncryptMonitoringIdentityInfo(identityInfo);

            return new MonitoringLaunchInfo
            {
                CompanyId = identityInfo.CompanyId,
                ServerName = identityInfo.ServerName,
                EncryptedData = encryptedData
            };
        }

        private string EncryptMonitoringIdentityInfo(MonitoringIdentityInfo identityInfo)  
        {  
            var json = JsonConvert.SerializeObject(identityInfo);
            var serializedData = Encoding.UTF8.GetBytes(json);  
  
            return _encryptor.Encrypt(Security.Crypto.Web.NetStandard.DataProtection.All, serializedData);  
        }

        private async Task<List<MonitoringEvent>> GetStartAudioEvents(int recordId, TimeSpan clientServerDifference)
        {
            var result = new List<MonitoringEvent>();
            try
            {
                var newAudioIdentities = (await _supervisorService.GetAudioIdentitiesAsync(recordId)).GetAudioIdentitiesResult.Select(
                    x => new AudioIdentityObject()
                    {
                        ID = x.ID,
                        Name = x.Name,
                        TimeStamp = x.TimeStamp,
                        DialerId = x.DialerId
                    }).ToList();


                foreach (var newAudioIdentity in newAudioIdentities)
                {
                    result.Add(CreateAudioEvent(clientServerDifference, newAudioIdentity));
                }

            }
            catch (Exception ex)
            {
                // unable to download audio file
                _logger.LogError(ex, ex.Message);
                return result;
            }

            return result;
        }

        private MonitoringEvent CreateAudioEvent(TimeSpan clientServerDifference, AudioIdentityObject newAudioIdentity)
        {
            var audioStartStateData = new AudioStartStateData()
            {
                AudioRecordID = newAudioIdentity,
                Offset = clientServerDifference
            };
            var audioRecordInfo = new MonitoringEvent()
            {
                MessageType = (int)MonitoringMessageTypes.AudioStartMessage,
                Data = audioStartStateData,
                TimeStamp = newAudioIdentity.TimeStamp + clientServerDifference
            };

            return audioRecordInfo;
        }

        private async Task ChangeSurveyKeyword(bool shouldAddKeyword, int companyId, string projectId, int surveySid)
        {
            try
            {
                var isChanged = false;
                var projectInfo = await _surveyClient.GetSurveyInfo(projectId, CancellationToken.None);
                if (shouldAddKeyword)
                {
                    if (!projectInfo.KeywordExists(GeneralConstants.KeywordSavedByCati))
                    {
                        projectInfo.AddKeyword(GeneralConstants.KeywordSavedByCati);
                        isChanged = true;
                    }
                }
                else
                {
                    var anyOtherRetainedRecords = await _recordedInterviewsQueries.GetNumberOfRetainedRecordingsBySurvey(companyId, surveySid);
                    if (anyOtherRetainedRecords != 0)
                    {
                        return;
                    }
                    if (projectInfo.KeywordExists(GeneralConstants.KeywordSavedByCati))
                    {
                        projectInfo.DeleteKeyword(GeneralConstants.KeywordSavedByCati);
                        isChanged = true;
                    }
                }
                if (!isChanged)
                {
                    return;
                }
                await _surveyClient.PutSurveyInfo(projectId, projectInfo, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update project info with system keyword: " + ex.Message);
            }
        }

        private bool QuestionExists(string initialQuestion, List<StateEventInfo> events)
        {
            var questionEvents =
                events.Where(
                    x => x.MessageType == MonitoringMessageTypes.InterviewPageBrowserQuestionSelectedMessage);

            var initialQuestionEvents = questionEvents.Select((item) => (QuestionSelectedStateData)StateEventInfoDepacker.DeserializeState(item.MessageType, item.State))
                .Where(x => x.QuestionId != null && x.QuestionId.Equals(initialQuestion, StringComparison.OrdinalIgnoreCase)).ToList();

            return initialQuestionEvents.Any();
        }
    }
}
