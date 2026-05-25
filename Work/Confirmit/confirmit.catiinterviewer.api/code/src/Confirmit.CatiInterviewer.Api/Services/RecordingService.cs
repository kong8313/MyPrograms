using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.Contracts;
using Confirmit.CATI.Monitoring.Common.StateData;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Events;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Ionic.Zlib;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using EventInfo = Confirmit.CatiInterviewer.Api.Controllers.Dto.EventInfo;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class RecordingService : IRecordingService, IEventService
    {
        private readonly IRecordingQueries _recordingQueries;
        private readonly ISqlConnectionProvider _connectionProvider;
        private readonly ITaskQueries _taskQueries;
        private readonly ITimeService _timeService;
        private readonly IMonitoringQueries _monitoringQueries;
        private readonly ILogger<RecordingService> _logger;
        private readonly IMessageBrokerService _messageBrokerService;
        private readonly IAudioMonitoringService _audioMonitoringService;

        public RecordingService(IRecordingQueries recordingQueries,
            ITimeService timeService,
            IMonitoringQueries monitoringQueries,
            ILogger<RecordingService> logger,
            IMessageBrokerService messageBrokerService,
            IAudioMonitoringService audioMonitoringService,
            ITaskQueries taskQueries, 
            ISqlConnectionProvider connectionProvider)
        {
            _recordingQueries = recordingQueries;
            _timeService = timeService;
            _monitoringQueries = monitoringQueries;
            _logger = logger;
            _messageBrokerService = messageBrokerService;
            _audioMonitoringService = audioMonitoringService;
            _taskQueries = taskQueries;
            _connectionProvider = connectionProvider;
        }

        private static readonly DateTime EmptyRecordTimeStamp = SqlDateTime.MinValue.Value;

        private static readonly JsonSerializerSettings JsonSettings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
            SerializationBinder = new EventStateSerializationBinder()
        };
        
        public async Task<int> CreateRecordingRecord(PersonInfo person, CallInfo call, InterviewInfo interview, bool hasAudio)
        {
            using (new ExecutionTimeLogger())
            {
                var record = await _recordingQueries.TryGetRecordingInfoByCallId(person.CompanyId, call.Id);

                if (record != null)
                {
                    var isValidRecord = record.InterviewId == interview.InterviewId &&
                                        record.SurveyId == interview.SurveyId &&
                                        record.PersonId == person.Id;

                    if (!isValidRecord)
                    {
                        _logger.LogError(
                            $"Existing deferred monitoring record for callId = {call.Id} is not valid." +
                            $" Record from database: Survey = {record.SurveyId}, Person = {record.PersonId}, InterviewId = {record.InterviewId}." +
                            $" Expected values: Survey = {interview.SurveyId}, Person = {person.Id}, InterviewId = {interview.InterviewId}");

                        await _recordingQueries.ClearCallId(person.CompanyId, record.Id);
                        record = null;
                    }
                }

                if (record == null)
                {
                    return await _recordingQueries.InsertRecordingRecord(person.CompanyId,
                        new PersonRecording
                        {
                            TimeStamp = EmptyRecordTimeStamp,
                            ClientTimeUtc = EmptyRecordTimeStamp,
                            ServerTimeUtc = EmptyRecordTimeStamp,
                            HasAudio = hasAudio,
                            RequestAudio = hasAudio,
                            InterviewId = interview.InterviewId,
                            IsComplete = false,
                            IsRecording = true,
                            PersonId = person.Id,
                            SurveyId = interview.SurveyId,
                            EventsFile = new byte[0],
                            CallId = call.Id,
                            CallCenterId = person.CallCenterId,
                            RespondentName = interview.RespondentName,
                            TelephoneNumber = interview.PhoneNumber,
                            InterviewDuration = 0,
                            RecordCreationTime = _timeService.GetUtcNow()
                        });
                }

                return record.Id;
            }
        }

        public async Task SaveEvents(int companyId, int personId, EventsBatchData batch)
        {
            await SaveEventsToDeferredMonitoring(companyId, batch);
            await SaveEventsToLiveMonitoring(companyId, personId, batch);
        }

        private async Task SaveEventsToLiveMonitoring(int companyId, int personId, EventsBatchData batch)
        {
            var activeSession = await _monitoringQueries.GetMonitoringRecord(companyId, personId);

            if (activeSession == null)
            {
                return;
            }

            var eventsForCurrentSession = batch.Events.Where(x => x.MonitoringId == activeSession.SessionId).ToArray();

            if (!eventsForCurrentSession.Any())
            {
                return;
            }

            if (activeSession.IsWebMonitoring)
            {
                await SendEventsToMessageBroker(companyId, activeSession, eventsForCurrentSession);
            }
            else
            {
                await SaveLiveMonitoringEventsToDatabase(companyId, personId, activeSession, eventsForCurrentSession);
            }
        }

        private async Task SendEventsToMessageBroker(int companyId, PersonMonitoring activeSession, IEnumerable<EventInfo> events)
        {
            DateTime? timeCallDelivered = null;
            // Need timeCallDelivered time for not permitted monitoring to display total interviewing duration
            if (!activeSession.IsLiveMonitoringEnabled)
            {
                using (var connection = _connectionProvider.GetConnectionForSpecificCompany(companyId))
                {
                    timeCallDelivered = await _taskQueries.GetTimeCallDeliveredByPersonId(connection, activeSession.PersonId);
                }
            }
            var monitoringEvents = activeSession.IsLiveMonitoringEnabled ? events.Select(x => new MonitoringEvent()
                {
                    MessageType = (int)x.Type,
                    TimeStamp = x.Time,
                    Data = x.State
                }) :
                events.Select(x => CreateNotPermittedEvent(x, timeCallDelivered));

            _messageBrokerService.SendLiveMonitoringEvents(companyId, activeSession.SessionId, monitoringEvents.OrderBy(x => x.TimeStamp).ToArray());
        }

        public async Task<bool> StopAudioMonitoring(int companyId, int interviewerId)
        {
            if (!await _audioMonitoringService.DoesAudioSessionExist(companyId, interviewerId))
            {
                return false;
            }

            var activeSession = await _monitoringQueries.GetMonitoringRecord(companyId, interviewerId);
            try
            {
                if (activeSession == null) return false;

                await _audioMonitoringService.StopAudioMonitoring(companyId, activeSession.SupervisorName, interviewerId);
                _messageBrokerService.SendAudioMonitoringStatusChangedToSupervisor(companyId, interviewerId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task NotifySupervisorInterviewerLogoutIfNeeded(int companyId, int personId)
        {
            var activeSession = await _monitoringQueries.GetMonitoringRecord(companyId, personId);

            if (activeSession == null || !activeSession.IsWebMonitoring)
            {
                return;
            }
            NotifySupervisorInterviewerLogout(companyId, activeSession.SessionId);
        }

        public void NotifySupervisorInterviewerLogout(int companyId, long activeSessionId)
        {
            var interviewerLoggedOutEvent = new MonitoringEvent()
            {
                MessageType = (int)MonitoringMessageTypes.InterviewerLoggedOutMessage,
                TimeStamp = DateTime.Now,
            };
            _messageBrokerService.SendLiveMonitoringEvents(companyId, activeSessionId,
                new List<MonitoringEvent>() { interviewerLoggedOutEvent });
        }

        private MonitoringEvent CreateNotPermittedEvent(EventInfo evt, DateTime? timeCallDelivered)
        {
            var notPermittedEvent = new MonitoringEvent
            {
                MessageType = (int)MonitoringMessageTypes.MonitoringNotPermittedMessage,
                TimeStamp = DateTime.Now,
            };

            switch (evt.Type)
            {
                case MonitoringMessageTypes.MonitoringInitialMessage:
                    var monitoringInitialData = (MonitoringInitialStateData)evt.State;
                    notPermittedEvent.Data = new MonitoringNotPermittedStateData { SurveyName = monitoringInitialData.InterviewBrowserState.SurveyName, SurveyId = monitoringInitialData.InterviewBrowserState.SurveyId, InterviewId = monitoringInitialData.InterviewBrowserState.InterviewId, TimeCallDelivered = timeCallDelivered};
                    break;
                case MonitoringMessageTypes.InterviewPageBrowserQuestionSelectedMessage:
                    var questionSelectedData = (QuestionSelectedStateData)evt.State;
                    notPermittedEvent.Data = new MonitoringNotPermittedStateData { Position = questionSelectedData.QuestionId };
                    break;
                case MonitoringMessageTypes.InterviewInitialMessage:
                    var interviewInitialData = (InterviewingInitialStateData)evt.State;
                    notPermittedEvent.Data = new MonitoringNotPermittedStateData { SurveyName = interviewInitialData.SurveyName, SurveyId = interviewInitialData.SurveyId, InterviewId = interviewInitialData.InterviewId, TimeCallDelivered = timeCallDelivered};
                    break;
                default:
                    notPermittedEvent.Data = null;
                    break;
            }

            return notPermittedEvent;
        }

        private async Task SaveLiveMonitoringEventsToDatabase(int companyId, int personId, PersonMonitoring activeSession, IEnumerable<EventInfo> events)
        {
            var monitoringEvents = events.Select(x => new StateEventInfo()
            {
                MessageType = x.Type,
                TimeStamp = x.Time,
                State = SerializeState(x.Type, x.State)
            }).OrderBy(x => x.TimeStamp).ToArray();

            var timestamp = monitoringEvents.First().TimeStamp;
            var package = CreatePackage(monitoringEvents);
            await _monitoringQueries.InsertMonitoringEventRecord(companyId, personId, activeSession.SessionId,
                timestamp, package);
        }

        private async Task SaveEventsToDeferredMonitoring(int companyId, EventsBatchData batch)
        {
            var serverUtcTime = _timeService.GetUtcNow();

            var recordingEventsByInterviews = batch.Events.Where(x => x.RecordingId != null).GroupBy(x => (int)x.RecordingId);

            foreach (var events in recordingEventsByInterviews)
            {
                var recording = await _recordingQueries.TryGetRecordingInfo(companyId, events.Key);

                if (recording == null)
                    continue;

                var stateEvents = ModifyRecordingEventsIfNeeded(companyId, recording, events.ToArray());

                if (stateEvents.Length <= 0)
                    continue;

                var timestamp = stateEvents.First().TimeStamp;
                var completed = stateEvents.Last().MessageType == MonitoringMessageTypes.InterviewFinishMessage;

                var package = CreatePackage(stateEvents);

                await _recordingQueries.AppendRecordingEventsIfNeeded(companyId, recording.Id, timestamp, package, completed, batch.ClientUtcTime, serverUtcTime);
            }
        }

        private StateEventInfo[] ModifyRecordingEventsIfNeeded(int companyId, PersonRecordingInfo recording, EventInfo[] events)
        {
            // Monitoring console requires that StartIntreview and InitialInterview events should be presented in events stream. To make it more
            // stable we guarantee that first saved events batch contains these events. Also we remove these events for all second batches. 

            IEnumerable<EventInfo> modifiedEvents = events;
            if (recording.HasEvents)
            {
                modifiedEvents = events.Select((@event) =>
                    {
                        if (@event.Type == MonitoringMessageTypes.InterviewStartMessage)
                        {
                            return null;
                        }

                        if (@event.Type == MonitoringMessageTypes.InterviewInitialMessage)
                        {
                            return new EventInfo()
                            {
                                Type = MonitoringMessageTypes.InterviewPageBrowserPageCompletedMessage,
                                Time = @event.Time,
                                State = new DocumentCompletedStateData()
                                { PageContent = (@event.State as InterviewingInitialStateData)?.PageContent }
                            };
                        }

                        return @event;
                    })
                    .Where(x => x != null);
            }
            else
            {
                var time = events.Min(x => x.Time);
                var interviewStartEvent = events.Any(x => x.Type == MonitoringMessageTypes.InterviewStartMessage) ? null : new EventInfo()
                {
                    Type = MonitoringMessageTypes.InterviewStartMessage,
                    Time = time.AddMilliseconds(-2),
                    State = new InterviewStartStateData
                    {
                        InterviewID = recording.InterviewId,
                        SurveyID = recording.SurveyId,
                        IsJumpingSupported = true,
                    }
                };
                var interviewInitialEvent = events.Any(x => x.Type == MonitoringMessageTypes.InterviewInitialMessage) ? null : new EventInfo()
                {
                    Type = MonitoringMessageTypes.InterviewInitialMessage,
                    Time = time.AddMilliseconds(-1),
                    State = new InterviewingInitialStateData()
                };
                modifiedEvents = new[]
                {
                        interviewStartEvent, interviewInitialEvent
                }.Where(x => x != null).Concat(events);
            }

            return modifiedEvents.Select(x => new StateEventInfo()
            {
                MessageType = x.Type,
                TimeStamp = x.Time,
                State = SerializeState(x.Type, x.State)
            })
                .ToArray();
        }

        public async Task UpdateRecordingRecord(int companyId, int recordingId, int its)
        {
            using (new ExecutionTimeLogger())
            {
                await _recordingQueries.UpdateRecordingExtendedStatus(companyId, recordingId, _timeService.GetUtcNow(), its);
            }
        }

        private byte[] CreatePackage(IEnumerable<StateEventInfo> events)
        {
            using var packetStream = new MemoryStream(16 * 1024);

            using (var deflateStream = new DeflateStream(packetStream, CompressionMode.Compress, true))
            using (var streamWriter = new StreamWriter(deflateStream, new UTF8Encoding(false)))
            using (var jsonWriter = new JsonTextWriter(streamWriter))
            {
                var serializer = JsonSerializer.Create(JsonSettings);
                serializer.Serialize(jsonWriter, events);
            }

            return packetStream.ToArray();
        }
      
        private static byte[] SerializeState(MonitoringMessageTypes type, BaseStateData obj)
        {
            if (obj == null)
                return [];

            // Serialize to JSON
            string json = JsonConvert.SerializeObject(obj, typeof(BaseStateData), JsonSettings);

            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

            // Apply compression only for selected message types
            if (type == MonitoringMessageTypes.MonitoringInitialMessage ||
                type == MonitoringMessageTypes.InterviewInitialMessage ||
                type == MonitoringMessageTypes.InterviewPageBrowserPageCompletedMessage)
            {
                using var tmp = new MemoryStream();
                using (var compressed = new DeflateStream(tmp, CompressionMode.Compress, true))
                {
                    compressed.Write(jsonBytes, 0, jsonBytes.Length);
                }

                return tmp.ToArray();
            }

            return jsonBytes;
        }
        
        public async Task UpdateLiveMonitoringStateInDb(int companyId, long monitoringSessionId, bool isLiveMonitoringEnabled)
        {
            await _monitoringQueries.UpdateIsLiveMonitoringEnabled(companyId, monitoringSessionId, isLiveMonitoringEnabled);
        }
    }
}
