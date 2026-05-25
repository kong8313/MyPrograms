using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleLiveMonitoringController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case UpdateLiveMonitoringStateEvent liveMonitoringStateEvent when state != null:
                    state.Monitoring.Started = liveMonitoringStateEvent.Started;
                    state.Monitoring.SessionId = liveMonitoringStateEvent.SessionId;
                    break;
                case InterviewingWorkflowController.CompletedEvent _:
                    state.Monitoring.Enabled = null;
                    break;
                case InterviewingOperationController.StartEvent operation:
                    if (state.Monitoring.Started && state.Monitoring.SessionId.HasValue)
                    {
                        var isLiveMonitoringEnabled = operation.Data.Survey.IsLiveMonitoringEnabled || (state.Monitoring.Enabled.HasValue && state.Monitoring.Enabled.Value);
                        scheduler.Schedule("UpdateLiveMonitoringState", dispatcher => UpdateLiveMonitoringState(state, isLiveMonitoringEnabled, dispatcher));

                        if (!isLiveMonitoringEnabled && state.Telephony.Dialer != null)
                        {
                            scheduler.Schedule("StopAudioMonitoring", dispatcher => StopAudioMonitoring(state, dispatcher));
                        }
                    }
                    break;
                case InterviewingOperationController.CompletedEvent _:
                    if (state.Monitoring.Started && state.Monitoring.SessionId.HasValue)
                    {
                        scheduler.Schedule("UpdateLiveMonitoringState", dispatcher => UpdateLiveMonitoringState(state, true, dispatcher));
                    }
                    break;
                case LogoutOperationController.StartEvent _:
                    if (state.Monitoring.Started && state.Monitoring.SessionId.HasValue)
                    {
                        scheduler.Schedule("NotifySupervisorInterviewerLogout", dispatcher => NotifySupervisorInterviewerLogout(state, dispatcher));
                    }
                    break;
            }
        }

        private static async Task UpdateLiveMonitoringState(ConsoleState state, bool isLiveMonitoringEnabled, IDispatcher dispatcher)
        {
            await dispatcher.RecordingService.UpdateLiveMonitoringStateInDb(state.Person.CompanyId, state.Monitoring.SessionId.Value, isLiveMonitoringEnabled);
        }

        private static async Task StopAudioMonitoring(ConsoleState state, IDispatcher dispatcher)
        {
            await dispatcher.RecordingService.StopAudioMonitoring(state.Person.CompanyId, state.Person.Id);
        }

        private static async Task NotifySupervisorInterviewerLogout(ConsoleState state, IDispatcher dispatcher)
        {
            await dispatcher.RecordingService.NotifySupervisorInterviewerLogoutIfNeeded(state.Person.CompanyId,
                state.Person.Id);
        }
    }
}
