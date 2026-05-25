using System;
using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsolePreferencesController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case SetInterviewLanguageEvent e when state != null:
                {
                    state.Preferences.InterviewLanguageId = e.InterviewLanguageId;
                    break;
                }
                case SelectTaskChoiceEvent e when state != null:
                 {
                     state.Preferences.SelectedTaskChoiceMode = e.TaskChoice;
                     break;
                 }
            }
        }
    }
}