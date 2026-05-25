using System.Collections.Generic;
using MultimideManagmentService;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args
{
    public class LoginArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public string AgentName;
        public AgentType AgentType;
        public string AgentExtension;
        public string UserId;
        public bool IsPredictive;
        public bool IsLocal;
        public KeyValuePair<string, string>[] AgentAttributes;
    }

    public class LogoutArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public bool IsPredictive;
    }

    public class SetGroupsArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public int[] Groups;
    }

    public class GoReadyArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
    }
    public class GoNotReadyArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public string BreakName;
    }

    public class SendNumberToAgentArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string AgentId { get; set; }
        public DialingMode DialingMode { get; set; }
        public int ContactId { get; set; }
        public int CallId { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsRecording { get; set; }
        public string CallerId { get; set; }
        public Dictionary<string, object> RespondentVariables { get; set; }
    }

    public class CompletePreviewArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string AgentId { get; set; }
        public int ContactId { get; set; }
        public int CallId { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsRecording { get; set; }
    }

    public class ConnectInboundCallToAgentArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string InboundCallId { get; set; }
        public CallInfo CallInfo { get; set; }
        public AudioMessageDescriptor AudioMessageDescriptor { get; set; }
    }

    public class DropInboundCallArgs
    {
        public int DialerId { get; set; }
        public string InboundCallId { get; set; }
        public AudioMessageDescriptor AudioMessageDescriptor { get; set; }
    }


    public class RedialArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string AgentId { get; set; }
        public int ContactId { get; set; }
        public int CallId { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsRecording { get; set; }
        public string CallerId { get; set; }
    }

    public class HangupArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string AgentId { get; set; }
        public int InterviewId { get; set; }
        public long CallId { get; set; }
    }

    public class IsPersonModeSupportedArgs
    {
        public int DialerId;
        public AgentTaskChoiceMode Mode;
    }

    public class KillAgentArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
    }

    public class SetCampaignArgs
    {
        public int DialerId;
        public long CampaignId;
        public int AgentId;
    }

    public class CompleteCallArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public bool MakeAgentReady;
        public string BreakName;
        public int InterviewStatusCode;
        public string InterviewStatusName;
        public int InterviewId;
        public long CallId;
    }

    public class SetNextInterviewArgs
    {
        public int DialerId;
        public long CampaignId;
        public string AgentId;
        public int CurrentInterviewStatusCode;
        public string CurrentInterviewStatusName;
        public long NextCampaignId;
        public int NextInterviewId;
        public long NextCallId;
    }

    public class StartPlaybackArgs
    {
        public int DialerId;
        public long CampaignId;
        public int InterviewId;
        public int CallId;
        public string FileName;
    }

    public class TransferStartArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string TransferId { get; set; }
        public int AgentId { get; set; }
        public TransferType TransferType { get; set; }
    }

    public class TransferSetTargetArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string TransferId { get; set; }
        public TargetType TargetType { get; set; }
        public string TargetResource { get; set; }
        public bool BorrowAgentsFromAllCampaigns { get; set; }
    }

    public class TransferSetConnectionStateArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string TransferId { get; set; }
        public ConnectionState State { get; set; }
    }

    public class TransferCompleteArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string TransferId { get; set; }
    }

    public class TransferCancelArgs
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string TransferId { get; set; }
    }

    public class RegisterAgentSoftphoneArgs
    {
        public int CompanyId { get; set; }
        public int DialerId { get; set; }
        public int AgentId { get; set; }
        public string AgentName { get; set; }
    }

    public class StartCustomIvrInterviewArgs
    {
        public int CompanyId { get; set; }
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public string AgentId { get; set; }
        public int InterviewId { get; set; }
        public long CallId { get; set; }
        public string RespondentSurveyLink { get; set; }
    }
}