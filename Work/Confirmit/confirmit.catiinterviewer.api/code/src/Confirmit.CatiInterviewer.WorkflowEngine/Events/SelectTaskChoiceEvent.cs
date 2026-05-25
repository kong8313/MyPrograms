using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SelectTaskChoiceEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public TaskChoiceMode TaskChoice { get; set; }
        public string Description => $"SelectTaskChoice[{TaskChoice.ToString()}]";

        public SelectTaskChoiceEvent()
        {
        }

        public int ActivityEventTypeId => ActivityEventType.TaskChoiceSelected;
        public string ActivityEventName => ActivityEventNames.TaskChoiceSelected;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["TaskChoice"] = TaskChoice.ToString()
            };
        }
    }
}
