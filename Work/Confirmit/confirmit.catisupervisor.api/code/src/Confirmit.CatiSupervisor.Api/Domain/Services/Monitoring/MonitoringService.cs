using System;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class MonitoringService : IMonitoringService
    {
        private readonly MonitoringQueries _monitoringQueries;
        private readonly ITaskQueries _taskQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly ILiveMonitoringService _liveMonitoringService;
        private readonly IAudioMonitoringService _audioMonitoringService;
        private readonly InterviewerActivityLogService _interviewerActivityLogService;
        private readonly SurveysQueries _surveysQueries;
        private readonly PersonMonitoringQueries _personMonitoringQueries;
        
        public MonitoringService(MonitoringQueries monitoringQueries,
            ITaskQueries taskQueries,
            IAudioMonitoringService audioMonitoringService,
            InterviewersQueries interviewersQueries,
            ILiveMonitoringService liveMonitoringService,
            InterviewerActivityLogService interviewerActivityLogService,
            SurveysQueries surveysQueries,
            PersonMonitoringQueries personMonitoringQueries)
        {
            _monitoringQueries = monitoringQueries;
            _taskQueries = taskQueries;
            _interviewersQueries = interviewersQueries;
            _liveMonitoringService = liveMonitoringService;
            _audioMonitoringService = audioMonitoringService;
            _interviewerActivityLogService = interviewerActivityLogService;
            _surveysQueries = surveysQueries;
            _personMonitoringQueries = personMonitoringQueries;
        }

        public async Task<StartMonitoringResult> StartMonitoring(int companyId, int interviewerId, string supervisorName,
            string telephoneNumber = null)
        {
            var interviewerActivityData = await _taskQueries.GetInterviewerActivityData(companyId, interviewerId);
            if (interviewerActivityData == null)
            {
                return new StartMonitoringResult() { ErrorMessage = $"Interviewer {interviewerId} is not logged in" };
            }

            var monitoringSessionId = DateTime.UtcNow.Ticks;

            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var activeMonitoring = await _monitoringQueries.GetActiveMonitoring(companyId, interviewerId);

                if (activeMonitoring != null)
                {
                    return new StartMonitoringResult() { ErrorMessage = $"Monitoring is already started by {activeMonitoring.SupervisorNameAlreadyMonitoring}" };
                }

                var isLiveMonitoringEnabled = await _liveMonitoringService.IsLiveMonitoringEnabled(companyId, interviewerActivityData);
                await _monitoringQueries.StartMonitoring(companyId, interviewerId, supervisorName, monitoringSessionId, telephoneNumber, isLiveMonitoringEnabled);

                transaction.Complete();
            }

            return new StartMonitoringResult() { MonitoringSessionId = monitoringSessionId };
        }

        public async Task<MonitoringData> GetMonitoringData(int companyId, int interviewerId, string monitoringSessionId)
        {
            var activeMonitoring = await _monitoringQueries.GetActiveMonitoring(companyId, interviewerId);

            if (activeMonitoring == null)
            {
                return new MonitoringData();
            }

            if (activeMonitoring.MonitoringSessionID.ToString() != monitoringSessionId)
            {
                return new MonitoringData() { ErrorMessage = $"Wrong monitoring session id: {monitoringSessionId}"};
            }

            var interviewerActivityData = await _taskQueries.GetInterviewerActivityData(companyId, interviewerId);

            var person = await _interviewersQueries.GetByIdAsync(interviewerId);

            return new MonitoringData()
            {
                MonitoringSessionId = activeMonitoring.MonitoringSessionID.ToString(),
                ProjectId = interviewerActivityData.ProjectId,
                ProjectName = interviewerActivityData.ProjectName,
                InterviewId = interviewerActivityData.InterviewId,
                InterviewerName = person.Name,
                Position = interviewerActivityData.State,
                InterviewState = interviewerActivityData.InterviewState,
                TimeCallDelivered = interviewerActivityData.TimeCallDelivered
            };
        }

        public async Task StopMonitoring(int companyId, int interviewerId, string monitoringSessionId)
        {
            var activeMonitoring = await _monitoringQueries.GetActiveMonitoring(companyId, interviewerId);

            if (activeMonitoring == null) 
            {
                return;
            }

            if (activeMonitoring.MonitoringSessionID.ToString() != monitoringSessionId) 
            { 
                throw new Exception(
                        $"Wrong monitoring session ID. Expected: [{activeMonitoring.MonitoringSessionID}], Actual: [{monitoringSessionId}]");
            }

            await _monitoringQueries.StopMonitoring(companyId, interviewerId, monitoringSessionId);
            await _audioMonitoringService.StopAudioMonitoring(companyId, activeMonitoring.SupervisorNameAlreadyMonitoring, interviewerId);
        }

        public async Task EnableLiveMonitoring(int companyId, int interviewerId, string projectId)
        {
            var activityEvent = new InterviewerActivityEvent(companyId, interviewerId);
            var task = await _taskQueries.GetByPerson(companyId, interviewerId);

            string jsonContext = SetIsLiveMonitoringEnabledToTrueInJsonContext(task.JsonContext);
            await _taskQueries.UpdateContext(companyId, interviewerId, jsonContext);
            
            await _personMonitoringQueries.SetLiveMonitoringState(companyId, interviewerId, true);

            activityEvent.UpdateEventPropertiesFromTask(task, projectId);
            await _interviewerActivityLogService.SaveAsync(activityEvent);
        }

        private string SetIsLiveMonitoringEnabledToTrueInJsonContext(string taskJsonContext)
        {
            var context = taskJsonContext != null 
                ? JsonConvert.DeserializeObject<Models.Database.Handmade.TaskContext>(taskJsonContext) 
                : new Models.Database.Handmade.TaskContext();
            context.IsLiveMonitoringEnabled = true;
            return JsonConvert.SerializeObject(context);
        }
    }
}