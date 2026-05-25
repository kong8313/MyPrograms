using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations
{
    public class BreakOperationController : BaseOperationController<BreakOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public BreakType BreakType { get; set; }

            public DateTime StartTime { get; set; }
        }

        public BreakOperationController() : base(OperationType.Break)
        {
        }

        public class StartEvent : IActivityLoggableEvent
        {
            public int BreakTypeId { get; }
            public int? SurveyId { get; }

            public StartEvent(int breakTypeId, int? surveyId)
            {
                BreakTypeId = breakTypeId;
                SurveyId = surveyId;
            }

            public int ActivityEventTypeId => ActivityEventType.BreakStarted;
            public string ActivityEventName => ActivityEventNames.BreakStarted;

            public Dictionary<string, string> GetActivityDetails()
            {
                var details = new Dictionary<string, string>
                {
                    ["BreakTypeId"] = BreakTypeId.ToString()
                };

                return details;
            }
        }

        public class CompletedEvent : IActivityLoggableEvent
        {
            public int ActivityEventTypeId => ActivityEventType.BreakEnded;
            public string ActivityEventName => ActivityEventNames.BreakCompleted;

            public Dictionary<string, string> GetActivityDetails() => [];
        }

        public static OperationStarter<State> Create(int breakTypeId, int? surveyId)
        {
            return new OperationStarter<State>(new StartEvent(breakTypeId, surveyId));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.BreakType = state.Settings.BreakTypes.First(x => x.Id == e.BreakTypeId);
                    operation.StartTime = scheduler.GetUtcNow();
                    break;
                case UpdateBreakIntentEvent e when e.BreakTypeId == null:
                    scheduler.Schedule(new CompletedEvent());
                    break;
                case UpdateLogoutIntentEvent e when e.LogoutIntent:
                    scheduler.Schedule(new CompletedEvent());
                    break;
            }
        }

    }
}
