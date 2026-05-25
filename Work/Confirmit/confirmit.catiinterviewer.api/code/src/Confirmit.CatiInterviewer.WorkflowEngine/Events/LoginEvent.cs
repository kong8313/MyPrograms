using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class LoginEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public PersonInfo Person { get; }
        public string Domain { get; }
        public string StationId { get; }
        public string JwtToken { get; }
        public Settings Settings { get; }
        public string Description => $"Login[FullName={Person.FullName}, TaskChoice={Person.TaskChoice}, DialType={Person.DialType}]";

        // IActivityLoggableEvent implementation
        public int ActivityEventTypeId => ActivityEventType.InterviewerLoggedIn;
        public string ActivityEventName => ActivityEventNames.LoggedIn;

        public LoginEvent(PersonInfo person, string domain, string stationId, string jwtToken, Settings settings)
        {
            Person = person;
            Domain = domain;
            StationId = stationId?? "";
            JwtToken = jwtToken;
            Settings = settings;
        }

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["FullName"] = Person.FullName,
                ["TaskChoice"] = Person.TaskChoice.ToString(),
                ["DialType"] = Person.DialType.ToString(),
                ["Domain"] = Domain,
                ["StationId"] = StationId
            };
        }
    }
}