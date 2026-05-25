using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class EventService
    {
        public static EventInfo GetEventInfo(IEvent evt)
        {
            return new EventInfo
            {
                Name = GetName(evt),
                Description = GetDescription(evt) ?? GetName(evt)
            };
        }
        
        public static string GetName(IEvent evt)
        {
            if (evt == null)
                return $"Event.Null";

            if (evt is EventCommand command)
                return $"Command.{command.Type}";

            var type = evt.GetType();

            var name = type.FullName.Substring(type.Namespace.Length + 1);

            name = name
                .Replace("OperationController", "")
                .Replace("WorkflowController", "")
                .Replace("Event","");

            return $"Event.{name}";
        }
        
        public static string GetDescription(IEvent evt)
        {
            if (evt is IEventWithDescription eventWithDescription)
            {
                return "Event." + eventWithDescription.Description;
            }

            if (evt is IIntentEvent intentEvent)
            {
                var state = intentEvent.Active ? "Active" : "Not active";
                return $"{GetName(evt)}['{state}']";
            }

            return null;
        }
    }

    public class EventInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
