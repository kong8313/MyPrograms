using System;
using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class CompleteInterviewEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public int Its{ get; set; }

        public string Description => $"CompleteInterview[Its={Its}]";

        public int ActivityEventTypeId => ActivityEventType.InterviewCompleted;
        public string ActivityEventName => ActivityEventNames.InterviewCompleted;

        public Dictionary<string, string> GetActivityDetails()
        {
            var details = new Dictionary<string, string>
            {
                ["Its"] = Its.ToString()
            };

            var statusName = Enum.GetName(typeof(CallOutcome), Its);
            if (statusName != null)
            {
                details["StatusName"] = statusName;
            }

            return details;
        }
    }
}