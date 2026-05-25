using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using MultimideManagmentService;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface ITelephonyManagementService
    {
        Task<int> Telephony_LoginAsync(int dialerId, long campaignId, string agentId, string agentName,
            AgentType agentType, string agentExtension, string userId, bool isPredictive, bool isLocal,
            KeyValuePair<string, string>[] agentAttributes);

        Task<int> Telephony_LogoutAsync(int dialerId, long campaignId, bool isPredictive, string agentId);

        Task<int> Telephony_KillAgentAsync(int dialerId, long campaignId, string agentId);

        Task<int> Telephony_SetCampaignAsync(int dialerId, long campaignId, int agentId);

        Task<int> Telephony_SetGroupsAsync(int dialerId, long campaignId, string agentId, int[] groups);

        Task<int> Telephony_GoReadyAsync(int dialerId, long campaignId, string agentId);

        Task<int> Telephony_GoNotReadyAsync(int dialerId, long campaignId, string agentId, string breakName);

        Task<int> Telephony_SendNumberToAgentAsync(int dialerId, long campaignId, string agentId,
            DialingMode dialingMode, int contactId, int callId, string phoneNumber, bool isRecording, string callerId, Dictionary<string, object> respondentVariables);

        Task<int> Telephony_SendNumberToAgentExAsync(int dialerId, long campaignId, string agentId,
            DialingMode dialingMode, int contactId, int callId, string phoneNumber, int callAgingTimeout,
            bool isRecording);

        Task<int> Telephony_RedialAsync(int dialerId, long campaignId, string agentId, int contactId, int callId,
            string phoneNumber, bool isRecording, string callerId);

        Task<int> Telephony_HangupAsync(int dialerId, long campaignId, string agentId, int interviewId, long callId);

        Task<int> Telephony_CompleteCallAsync(int dialerId, long campaignId, string agentId, bool makeAgentReady,
            string breakName, InterviewStatus status, int interviewId, long callId);

        Task<int> Telephony_SetNextInterviewAsync(int dialerId, long campaignId, string agentId,
            InterviewStatus currentInterviewStatus, long nextCampaignId, int nextInterviewId, long nextCallId);

        Task<int> Telephony_StopMonitorAsync(int dialerId, string sessionId);

        Task<int> Telephony_CompletePreviewAsync(int dialerId, long campaignId, string agentId, int contactId,
            int callId, string phoneNumber, bool isRecording);

        Task<int> Telephony_ConnectInboundCallToAgentAsync(int dialerId, long campaignId, string inboundCallId,
            CallInfo callInfo, AudioMessageDescriptor audioMessageDescriptor);

        Task<int> Telephony_DropInboundCallAsync(int dialerId, string inboundCallId, AudioMessageDescriptor audioMessageDescriptor);

        Task<int> Telephony_TransferStartAsync(int dialerId, long campaignId, string transferId, int agentId,
            TransferType transferType);

        Task<int> Telephony_TransferSetTargetAsync(int dialerId, long campaignId, string transferId,
            TargetType targetType, string targetResource, bool borrowAgentsFromAllCampaigns);

        Task<int> Telephony_TransferSetConnectionStateAsync(int dialerId, long campaignId, string transferId,
            ConnectionState state);

        Task<int> Telephony_TransferCompleteAsync(int dialerId, long campaignId, string transferId);

        Task<int> Telephony_TransferCancelAsync(int dialerId, long campaignId, string transferId);

        Task<Telephony_StartPlaybackResponse> Telephony_StartPlaybackAsync(Telephony_StartPlaybackRequest request);

        Task<int> Telephony_StopPlaybackAsync(int dialerId, long campaignId, string agentId, int callId);

        Task<int> Telephony_PauseOrResumePlaybackAsync(int dialerId, long campaignId, string agentId, int callId);

        Task<int> Telephony_IvrRenderVoiceXmlAsync(int companyId, int dialerId, long campaignId, int agentId, int contactId,
            string voiceXml);

        Task<Telephony_RegisterAgentSoftphoneResponse> Telephony_RegisterAgentSoftphoneAsync(Telephony_RegisterAgentSoftphoneRequest request);

        Task<int> Telephony_StartCustomIvrInterviewAsync(int dialerId, long campaignId, string agentId, int interviewId,
            long callId, string respondentSurveyLink);
    }
}

namespace MultimideManagmentService
{
    public partial class ManagementServiceClient : ITelephonyManagementService
    {
    }
}
