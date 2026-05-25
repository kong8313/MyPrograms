using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleState
    {
        public Settings Settings { get; set; }
        public PersonInfo Person { get; set; }
        public CallCenterInfo CallCenter { get; set; }
        public CallInfo ActiveCall { get; set; }
        public ConsoleOperationState Workflow { get; set; }
        public TaskChoiceSettings TaskChoice { get; set; }
        public ConsoleIntentsState Intents { get; set; } = new ConsoleIntentsState();
        public ConsolePreferencesState Preferences { get; set; } = new ConsolePreferencesState();
        public ConsoleTimesState Times { get; set; } = new ConsoleTimesState();
        public ConsoleMonitoringState Monitoring { get; set; } = new ConsoleMonitoringState();
        public ConsoleTelephonyState Telephony { get; set; } = new ConsoleTelephonyState();
        public ConsoleConnectionState ConnectionState { get; set; } = new ConsoleConnectionState();
        public string Domain { get; set; }
        public string JwtToken { get; set; }
        public int? SessionId { get; set; }
        public Message Message { get; set; }
        public SupervisorMessage SupervisorMessage { get; set; }
        public ConsoleTaskState Task { get; set; } = new ConsoleTaskState();
        public Dictionary<string, string> LastEventIds { get; set; } = new Dictionary<string, string>();
        public int UnreadMessageCount { get; set; }
        public int ETag { get; set; }
        public bool IsTerminateActive { get; set; }
        public SoftphoneClient SoftphoneClient { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleTaskState
    {
        public string CurrentQuestion { get; set; }
        public int? LinkedCallId { get; set; }
        public List<LinkedChainItem> LinkedChain { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleConnectionState
    {
        public DateTime? LastDisconnectedTime { get; set; }
        public string ConnectionId { get; set; }
        public bool Connected { get; set; }
        public string MessageBrokerRoutingKey { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleMonitoringState
    {
        public bool? Enabled { get; set; }
        public bool Started { get; set; }
        public long? SessionId { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleIntentsState
    {
        public int? BreakTypeId { get; set; }
        public bool Logout { get; set; }
        public bool SelectTaskChoice { get; set; }
        public bool ChangeAutomaticSurveySeamless { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsolePreferencesState
    {
        public int? InterviewLanguageId { get; set; }
        public TaskChoiceMode? SelectedTaskChoiceMode { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleTimesState
    {
        public DateTime StartSessionTime { get; set; } = DateTime.MinValue;
        public DateTime? LastInterviewCompleteTime { get; set; }
        public DateTime? LastInterviewDeliveryTime { get; set; }
        public TimeSpan LastWaitingTime { get; set; }
        public TimeSpan LastInterviewingTime { get; set; }
        public DateTime? LastBreakStartTime { get; set; }
        public DateTime? LastBreakCompleteTime { get; set; }
        public TimeSpan LastBreakDuration { get; set; }
        public DateTime EndSessionTime { get; set; }
        public DateTime? LastOpenendReviewStartTime { get; set; }
        public TimeSpan LastOpenendReviewDuration { get; set; }
        public DateTime? FirstCallConnectedTime { get; set; }
        public DateTime? LastCallConnectionAttempt { get; set; }
        public DateTime? LastCallDisconnectedTime { get; set; }
        public TimeSpan LastPreviewTime { get; set; }
        public TimeSpan LastWrapTime { get; set; }
        public TimeSpan LastConnectedTime { get; set; }

        public DateTime LastWaitingStartTime => GetMaxDateTime(StartSessionTime, LastInterviewCompleteTime,
            LastBreakCompleteTime);

        public DateTime? InterviewDeliveryStartedTime { get; set; }
        public TimeSpan DisplayTime { get; set; }
        public DateTime? InterviewDisplayedTime { get; set; }

        private DateTime GetMaxDateTime(params DateTime?[] values)
        {
            return values.Where(x => x != null).Max(x => x.Value);
        }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class TaskContext
    {
        public long Id { get; set; }
        public string TransferId { get; set; }
        public DateTime ActiveDialStart { get; set; }
        public TransferOptions TransferOptions { get; set; }
        public string DialerCallerId { get; set; }
        public string TelephoneNumber { get; set; }
        public int? RingTime { get; set; }
        public CallOutcome? DialerCallOutcome { get; set; }
        public Dictionary<string, string> CallOutcomeMetadata { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleTelephonyState
    {
        //Profile
        public string StationId { get; set; } = "";

        public bool DisabledByInterviewer { get; set; }
        public DialerConfiguration Dialer { get; set; }

        public long? CampaignId { get; set; }
        public bool IsPredictive { get; set; }

        //Interviewer
        public bool IsAgentAvailableForInterviewing { get; set; }

        //Connection state
        public DialerErrorCode Error { get; set; }
        public TaskContext ActiveDial { get; set; }
        public int? CallId { get; set; }

        //History
        public List<DialHistory> DialHistories { get; set; } = new List<DialHistory>();

        //Events
        public CallOutcomeEvent LastDialerCallOutcomeEvent { get; set; }
        public ScreenPopEvent LastDialerScreenPopEvent { get; set; }
        public bool IsDialerReloginNeeded { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class DialerConfiguration
    {
        //dialer configuration
        public int DialerId { get; set; }
        public int? BoundSurveyId { get; set; }
        
        public int[] AvailableDialerIds { get; set; }

        //connection settings
        public string ExtensionNumber { get; set; }
        public bool IsLocalExtensionNumber { get; set; }

        //Dialer attributes
        public DialType DialType { get; set; }
        public bool IsReloginNeededOnSurveyChange { get; set; }
        public bool IsDynamicExtensionNumberAllowed { get; set; }
        public bool IsPauseOrResumePlaybackSupported { get; set; }
    }

    /// <summary>
    /// State of interview transfer.
    /// </summary>
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ConsoleTransferState
    {
        //can be unnullable after upgrade CATI backend
        public ConnectionState? ConnectionState { get; set; }
        /// <summary>
        /// Transfer initiator agent.
        /// </summary>
        public TransferParticipant Initiator { get; set; }

        /// <summary>
        /// Respondent of interview.
        /// </summary>
        public TransferParticipant Respondent { get; set; }

        /// <summary>
        /// Target of transfer interview.
        /// </summary>
        public TransferParticipant Target { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing.
    /// Also, this structure is used in Task.Context and should be compatible with old backend
    /// </remarks>
    public class TransferOptions
    {
        public string Resource { get; set; }

        public TransferType Type { get; set; }

        public TransferInitiator Initiator { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class Message
    {
        public Severity Severity { get; set; }
        public string MessageCode { get; set; }
        public Dictionary<string, string> Parameters { get; set; }

        public override bool Equals(object obj)
        {
            return obj is Message message &&
                   Severity == message.Severity &&
                   MessageCode == message.MessageCode;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Severity, MessageCode);
        }
    }

    public class SupervisorMessage
    {
        public string Message { get; set; }
        public string SupervisorName { get; set; }
        public Guid Id { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class DialHistory
    {
        public long DialId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
        public string DialerCallerId { get; set; }
        public string TelephoneNumber { get; set; }
        public int? RingTime { get; set; }
        public CallOutcome? DialerCallOutcome { get; set; }
        public Dictionary<string, string> CallOutcomeMetadata { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class LinkedChainItem
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
    }

    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class SoftphoneClient
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FrontendUrl { get; set; }
        public string Host { get; set; }
    }
}