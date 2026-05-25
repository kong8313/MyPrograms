using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class CallOutcomeEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public int DialerId { get; set; }
        public string TenantId { get; set; }
        public long CampaignId { get; set; }
        public string ContactId { get; set; }
        public long CallId { get; set; }
        public CallOutcome CallOutcome { get; set; }
        public string DialerCallerId { get; set; }
        public int RingTime { get; set; }
        public Dictionary<string, string> CallOutcomeMetadata { get; set; }

        public CallOutcomeEvent(int dialerId, string tenantId, long campaignId, string contactId, long callId, CallOutcome callOutcome, string dialerCallerId, int ringTime, Dictionary<string, string> callOutcomeMetadata)
        {
            DialerId = dialerId;
            TenantId = tenantId;
            CampaignId = campaignId;
            ContactId = contactId;
            CallId = callId;
            CallOutcome = callOutcome;
            DialerCallerId = dialerCallerId;
            RingTime = ringTime;
            CallOutcomeMetadata = callOutcomeMetadata;
        }

        public string Description => $"CallOutcome[{CallOutcome}]";

        public int ActivityEventTypeId => CallOutcome == CallOutcome.Connected
            ? ActivityEventType.DialerCallConnected
            : ActivityEventType.DialerCallNotConnected;

        public string ActivityEventName => CallOutcome == CallOutcome.Connected
            ? ActivityEventNames.DialerCallConnected
            : ActivityEventNames.DialerCallNotConnected;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["CallOutcome"] = CallOutcome.ToString(),
                ["DialerId"] = DialerId.ToString(),
                ["CampaignId"] = CampaignId.ToString(),
                ["CallId"] = CallId.ToString(),
                ["DialerCallerId"] = DialerCallerId ?? string.Empty,
                ["RingTime"] = RingTime.ToString()
            };
        }
    }

    public class NotificationEvent : IEvent
    {
        public string Id { get; set; }

        public IEvent ChildEvent { get; set; }

        public NotificationEvent(string id, IEvent childEvent)
        {
            Id = id;
            ChildEvent = childEvent;
        }
    }

    public class AgentStateEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public int DialerId { get; }
        public long CampaignId { get; }
        public AgentState AgentState { get; }

        public AgentStateEvent(int dialerId, long campaignId, AgentState agentState)
        {
            DialerId = dialerId;
            CampaignId = campaignId;
            AgentState = agentState;
        }

        public string Description => $"AgentState[{AgentState}]";

        public int ActivityEventTypeId => AgentState == AgentState.LOGGEDIN 
            ? ActivityEventType.DialerLoggedIn 
            : AgentState == AgentState.LOGGEDOUT 
                ? ActivityEventType.DialerLoggedOut 
                : ActivityEventType.DialerAgentStateChanged;

        public string ActivityEventName => AgentState == AgentState.LOGGEDIN 
            ? ActivityEventNames.DialerLoggedIn 
            : AgentState == AgentState.LOGGEDOUT 
                ? ActivityEventNames.DialerLoggedOut 
                : ActivityEventNames.DialerAgentStateChanged;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["AgentState"] = AgentState.ToString(),
                ["DialerId"] = DialerId.ToString(),
                ["CampaignId"] = CampaignId.ToString()
            };
        }
    }

    public class ScreenPopEvent : IActivityLoggableEvent
    {
        public int DialerId { get; set; }
        public string CustomerId { get; set; }
        public long CampaignId { get; set; }
        public string ContactId { get; set; }
        public long CallId { get; set; }
        public DialingMode CallDialingMode { get; set; }
        public ScreenPopEvent() { }

        public ScreenPopEvent(int dialerId, string customerId, long campaignId, string contactId, long callId, DialingMode callDialingMode)
        {
            DialerId = dialerId;
            CustomerId = customerId;
            CampaignId = campaignId;
            ContactId = contactId;
            CallId = callId;
            CallDialingMode = callDialingMode;
        }

        public int ActivityEventTypeId => ActivityEventType.DialerPreviewInPredictiveCallReady;
        public string ActivityEventName => ActivityEventNames.DialerPreviewInPredictiveCallReady;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["DialerId"] = DialerId.ToString(),
                ["CampaignId"] = CampaignId.ToString(),
                ["CallId"] = CallId.ToString(),
                ["ContactId"] = ContactId ?? string.Empty,
                ["CallDialingMode"] = CallDialingMode.ToString()
            };
        }
    }

    public class CallDroppedByRespondentEvent : IActivityLoggableEvent
    {
        public int DialerId { get; }
        public long CampaignId { get; }
        public long CallId { get; }

        public CallDroppedByRespondentEvent(int dialerId, long campaignId, long callId)
        {
            DialerId = dialerId;
            CampaignId = campaignId;
            CallId = callId;
        }

        public int ActivityEventTypeId => ActivityEventType.DialerCallDroppedByRespondent;
        public string ActivityEventName => ActivityEventNames.DialerCallDroppedByRespondent;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["DialerId"] = DialerId.ToString(),
                ["CampaignId"] = CampaignId.ToString(),
                ["CallId"] = CallId.ToString()
            };
        }
    }

    public class IvrSubmitEvent : IEventWithDescription
    {
        public int DialerId { get; }
        public long CampaignId { get; }
        public int PersonId { get; }
        public KeyValuePair<string, string>[] Variables { get; }

        public string Description =>
            $"PersonId: {PersonId}, DialerId: {DialerId}, Variables: [{string.Join(";", Variables.Where(kv => !kv.Key.Contains("__")).Select(kv => $"{kv.Key}={kv.Value}"))}]";

    public IvrSubmitEvent(int dialerId, long campaignId, int personId, KeyValuePair<string, string>[] variables)
        {
            DialerId = dialerId;
            CampaignId = campaignId;
            PersonId = personId;
            Variables = variables;
        }
    }

    public class TransferStateEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public int DialerId { get; set; }
        public string TransferId { get; set; }
        public ConnectionState? ConnectionState { get; set; }
        public TransferParticipant Initiator { get; set; }
        public TransferParticipant Respondent { get; set; }
        public TransferParticipant Target { get; set; }
        public string Description =>
            $"TransferState[TransferId:{TransferId}, " +
            $"ConnectionState:{ConnectionState}, " +
            $"Initiator:" +
            $"[ParticipantType:{Initiator?.ParticipantType}, Resource:{Initiator?.Resource}, " +
            $"DialingState:{Initiator?.DialingState}, DialingStateOutcome:{Initiator?.DialingStateOutcome}], " +
            $"Respondent:" +
            $"[ParticipantType:{Respondent?.ParticipantType}, Resource:{Respondent?.Resource}, " +
            $"DialingState:{Respondent?.DialingState}, DialingStateOutcome:{Respondent?.DialingStateOutcome}], " +
            $"Target:" +
            $"[ParticipantType:{Target?.ParticipantType}, Resource:{Target?.Resource}, " +
            $"DialingState:{Target?.DialingState}, DialingStateOutcome:{Target?.DialingStateOutcome}]]";

        public int ActivityEventTypeId => ActivityEventType.DialerTransferStateChanged;
        public string ActivityEventName => ActivityEventNames.DialerTransferStateChanged;

        public Dictionary<string, string> GetActivityDetails()
        {
            var details = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(TransferId))
            {
                details["TransferId"] = TransferId;
            }
            if (ConnectionState.HasValue)
            {
                details["ConnectionState"] = ConnectionState.Value.ToString();
            }
            if (Initiator != null)
            {
                details["InitiatorDialingState"] = Initiator.DialingState.ToString();
                details["InitiatorResource"] = Initiator.Resource ?? string.Empty;
            }
            if (Respondent != null)
            {
                details["RespondentDialingState"] = Respondent.DialingState.ToString();
            }
            if (Target != null)
            {
                details["TargetDialingState"] = Target.DialingState.ToString();
                details["TargetResource"] = Target.Resource ?? string.Empty;
            }
            return details;
        }
    }

    public class CustomIvrInterviewEndEvent : IEventWithDescription
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public int PersonId { get; set; }
        public int InterviewId { get; set; }
        public long CallId { get; set; }
        public CallOutcome CallOutcome { get; set; }
        public string Description => $"PersonId: {PersonId}, DialerId: {DialerId}, CallId: {CallId}, CallOutcome: {CallOutcome}";

        public CustomIvrInterviewEndEvent(int dialerId, long campaignId, int personId, int interviewId, long callId, CallOutcome callOutcome)
        {
            DialerId = dialerId;
            CampaignId = campaignId;
            PersonId = personId;
            InterviewId = interviewId;
            CallId = callId;
            CallOutcome = callOutcome;
        }
    }

    public enum AgentState
    {
        LOGGEDIN = 1,
        NOTREADY = 2,
        READY = 3,
        LOGGEDOUT = 4
    }
}
