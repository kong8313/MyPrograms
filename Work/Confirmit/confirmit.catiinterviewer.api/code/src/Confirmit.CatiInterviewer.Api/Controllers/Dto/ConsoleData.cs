using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class ConsoleData
    {
        public PersonData Person { get; set; } = new PersonData();
        public OperationData Operation { get; set; }
        public IntentsData Intents { get; set; } = new IntentsData();
        public PreferencesData Preferences { get; set; } = new PreferencesData();
        public List<CommandData> Commands { get; set; }
        public TelephonyData Telephony { get; set; }
        public string Domain { get; set; }
        public MonitoringData Monitoring { get; set; }
        public DateTime Timestamp { get; set; }
        public MessageData Message { get; set; }
        public SupervisorMessageData SupervisorMessage { get; set; }
        public SettingsData Settings { get; set; }
        public int UnreadMessageCount { get; set; }
        public int ETag { get; set; }
        public bool IsTerminateActive { get; set; }
        public SoftphoneClientData SoftphoneClient { get; set; }
    }

    public class PersonData
    {
        public int CompanyId { get; set; }
        public int PersonId { get; set; }
        public string Name { get; set; }
        public TaskChoiceMode TaskChoice { get; set; }
        public DialType DialType { get; set; }
        public TaskChoiceMode[] TaskChoicePermissions { get; set; }
    }

    public class IntentsData
    {
        public bool Logout { get; set; }
        public int? BreakTypeId { get; set; }
        public bool SelectTaskChoice { get; set; }
    }

    public class MonitoringData
    {
        public bool Started { get; set; }
        public string Id { get; set; }
    }

    public class PreferencesData
    {
        public string SelectedTaskChoiceMode { get; set; }
    }

    public class SettingsData
    {
        public bool ShowRedialButton { get; set; }

        public bool ShowInternalCallTransferButton { get; set; }

        public bool ShowExternalCallTransferButton { get; set; }

        public bool EnablePreviousPageToolbarButton { get; set; }

        public bool EnableNextPageToolbarButton { get; set; }

        public bool EnableAppointmentToolbarButton { get; set; }

        public bool EnableRedoToolbarButton { get; set; }

        public bool EnableFastForwardToolbarButton { get; set; }

        public bool EnableRedialToolbarButton { get; set; }

        public bool EnableInternalCallTransferButton { get; set; }

        public bool EnableExternalCallTransferButton { get; set; }

        public bool EnableHangUpToolbarButton { get; set; }

        public bool EnableLogoutAfterFinishToolbarButton { get; set; }

        public bool EnableTerminateToolbarButton { get; set; }

        public bool EnableTakeBreakToolbarButton { get; set; }

        public bool EnableChangeTaskChoiceToolbarButton { get; set; }

        public bool EnableAppointmentsListToolbarButton { get; set; }

        public bool EnableRefreshToolbarButton { get; set; }

        public bool EnableLogoutToolbarButton { get; set; }

        public bool EnableRedialNewNumberRedialDialogAbility { get; set; }

        public bool EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes { get; set; }

        public bool EnableAbilityToCancelDial { get; set; }

        public bool EnableLogoutFromErrorAndWaitingScreen { get; set; }

        public bool EnableScriptErrorsLogging { get; set; }

        public bool EnableMessaging { get; set; }

        public bool EnableTwoWayMessaging { get; set; }

        public bool EnableSoftphoneIntegration { get; set; }

        public int GoodConnectionThresholdMs { get; set; }

        public int NormalConnectionThresholdMs { get; set; }

        public IEnumerable<BreakTypeData> BreakTypes { get; set; }

        public bool EnableAppointmentTimeZoneAdjustment { get; set; }

        public bool EnableAutomaticScrolling { get; set; }
        
        public bool EnforceCatiHostNameForSurveys { get; set; }
        
        public bool ManualDialTypeSelection { get; set; }
        public bool ShowPerformanceMetrics { get; set; }
        public bool EnableAgentAssistedDialling { get; set; }
        public bool EnableTCPA { get; set; }
    }

    public class BreakTypeData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsPaid { get; set; }
        public int? YellowThresholdInSec { get; set; }
        public int? RedThresholdInSec { get; set; }
    }

    public class CommandData
    {
        public string Name { get; set; }
        public string ETag { get; set; }
    }

    public enum OperationType
    {
        Interviewing,
        NoCalls,
        Waiting,
        Break,
        SelectingSurvey,
        SelectingTaskChoice,
        SelectingInterview,
        Confirm,
        ConfiguringTelephony,
        Error,
        Dialing,
        Redialing,
        Transfering,
        IncomingTransfer,
        LoginToSoftphone,
        SelectingDialType
    }

    public enum OperationStatus
    {
        Running,
        Completed,
        Failed,
        Canceled
    }

    public abstract class OperationData
    {
        public OperationType Type { get; set; }
        public DateTime OperationStartTime { get; set; }
    }

    public class SimpleOperationData : OperationData
    {
        public InternalOperationType InternalType { get; set; }
    }

    public class RecordingData
    {
        public bool Started { get; set; }
        public int Id { get; set; }
    }

    public class InterviewingOperationData : OperationData
    {
        public string ProjectId { get; set; }
        public int InterviewId { get; set; }
        public string InterviewUrl { get; set; }
        public int InterviewLanguage { get; set; }
        public DateTime StartTime { get; set; }
        public string SurveyName { get; set; }
        public IEnumerable<LanguageInfo> SurveyLanguages { get; set; }
        public int TimezoneDifferenceInMinutes { get; set; }
        public string RespondentTimezoneName { get; set; }
        public RecordingData Recording { get; set; }
        public bool Reviewing { get; set; }
        public CallTypes CallType { get; set; }
        public InternalTransferType? InternalTransferType { get; set; }
        public ExternalTransferType? ExternalTransferType { get; set; }
        public AppointmentData Appointment { get; set; }
        public SubOperationData Operation { get; set; }
        public DialConnectionState TelephoneConnection { get; set; }
        public bool IsLinkedInterview { get; set; }
        public string CurrentSoundFile { get; set; }
        public int RespondentTimezoneId { get; set; }
    }

    public class BreakOperationData : OperationData
    {
        public BreakTypeData BreakType { get; set; }

        public DateTime StartTime { get; set; }
    }

    public class NoCallsOperationData : OperationData
    {
        public string ReasonCode { get; set; }
    }

    public class ConfiguringTelephonyOperationData : OperationData
    {
        public string ExtensionNumber { get; set; }
        public bool IsExtensionNumberEditable { get; set; }
        public string StationId { get; set; }
    }

    public class ConfirmOperationData : OperationData
    {
        public string Incident { get; set; }
        public MessageData Message { get; set; }
        public ConfirmOption[] Options { get; set; }
    }

    public class ErrorOperationData : OperationData
    {
        public string Incident { get; set; }
        public MessageData Message { get; set; }
    }

    public class TelephonyData
    {
        public bool LoggedInToDialer { get; set; }
        public bool IsDialerAvailable { get; set; }
        public bool IsPauseOrResumePlaybackSupported { get; set; }
    }

    public abstract class SubOperationData
    {
        public OperationType Type { get; set; }
        public OperationStatus Status { get; set; }
    }

    public class DialOperationData : SubOperationData
    {
        public string PhoneNumber { get; set; }
        public string DialingText { get; set; }
    }


    public class RedialOperationData : SubOperationData
    {
        public string PhoneNumber { get; set; }
    }

    public class OutgoingTransferOperationData : BaseTransferOperationData
    {
        public bool Initialized { get; set; }
        public TransferOptions Options { get; set; }
    }

    public class IncomingTransferOperationData : BaseTransferOperationData
    {
        public bool Initialized { get; set; }
    }

    public class DialCompletedOperationData : SubOperationData
    {
        public int Outcome { get; set; }
        public string OutcomeName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class DialFailedOperationData : SubOperationData
    {
        public int ErrorCode { get; set; }
        public string ErrorName { get; set; }
    }

    public class RedialCompletedOperationData : SubOperationData
    {
        public int Outcome { get; set; }
        public string OutcomeName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class RedialFailedOperationData : SubOperationData
    {
        public int ErrorCode { get; set; }
        public string ErrorName { get; set; }
    }

    public class OutgoingTransferCompletedOperationData : SubOperationData
    {
        public TransferOptions Options { get; set; }
    }

    public abstract class BaseTransferOperationData : SubOperationData
    {
        public ConnectionState ConnectionState { get; set; }
        public TransferParticipant Initiator { get; set; }
        public TransferParticipant Respondent { get; set; }
        public TransferParticipant Target { get; set; }
    }

    public class IncomingTransferCompletedOperationData : BaseTransferOperationData
    {

    }

    public class OutgoingTransferFailedOperationData : SubOperationData { }

    public class SoftphoneClientData
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FrontendUrl { get; set; }
        public string Host { get; set; }
    }

}
