using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using System.Globalization;
using System.Threading.Tasks;
using static Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing.InterviewingOperationController;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class InterviewPlaybackController
    {
        public void Reduce(ConsoleState state, InterviewingOperationController.State interviewingState, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartPlaybackEvent e:
                    if (ShouldStartPlayback(interviewingState, e))
                    {
                        scheduler.Schedule("StartPlayback", dispatcher => StartPlayback(state, interviewingState, dispatcher, e.SoundFileName));
                    }
                    interviewingState.CurrentSoundFile = e.SoundFileName;
                    break;
                case StopPlaybackEvent _:
                    interviewingState.CurrentSoundFile = null;
                    scheduler.Schedule("StopPlayback", dispatcher => StopPlayback(state, interviewingState, dispatcher));
                    break;
                case PauseOrResumePlaybackEvent _:
                    scheduler.Schedule("PauseOrResumePlayback", dispatcher => PauseOrResumePlayback(state, interviewingState, dispatcher));
                    break;
            }
        }

        private static bool ShouldStartPlayback(InterviewingOperationController.State interviewingState, StartPlaybackEvent e)
        {
            // Dont start playback if it was initiated automatically and new SoundFile is the same as old SoundFile
            return !(e.StartPlaybackAutomatically && e.SoundFileName == interviewingState.CurrentSoundFile);
        }

        private static async Task StartPlayback(ConsoleState state, InterviewingOperationController.State operation, IDispatcher dispatcher, string filename)
        {
            try
            {
                var activeDial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, operation.Call.Id);
                if (activeDial != null)
                {
                    await dispatcher.TelephonyService.StartPlayback(
                        state.Person.CompanyId,
                        activeDial.DialerId,
                        activeDial.CampaignId,
                        activeDial.MainPersonId,
                        operation.Call.InterviewId,
                        operation.Call.Id,
                        filename);
                }
            }
            // Dialer might return exception but everything can still work fine
            catch (TelephonyException)
            {
            }
        }

        private static async Task StopPlayback(ConsoleState state, InterviewingOperationController.State operation, IDispatcher dispatcher)
        {
            try
            {
                var activeDial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, operation.Call.Id);
                if (activeDial != null)
                {
                    await dispatcher.TelephonyService.StopPlayback(
                        state.Person.CompanyId,
                        activeDial.DialerId,
                        activeDial.CampaignId,
                        activeDial.MainPersonId,
                        operation.Call.Id);
                }
            }
            catch (TelephonyException)
            {
            }
        }

        private static async Task PauseOrResumePlayback(ConsoleState state, InterviewingOperationController.State operation, IDispatcher dispatcher)
        {
            try
            {
                var activeDial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, operation.Call.Id);
                if (activeDial != null)
                {
                    await dispatcher.TelephonyService.PauseOrResumePlayback(state.Person.CompanyId,
                    activeDial.DialerId,
                    activeDial.CampaignId,
                    activeDial.MainPersonId,
                    operation.Call.Id);
                }
            }
            catch (TelephonyException)
            {
            }
        }
    }
}
