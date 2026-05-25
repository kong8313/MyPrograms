using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using ConnectionState = Confirmit.NetCore.Cati.Framework.Common.ConnectionState;
using TargetType = Confirmit.NetCore.Cati.Framework.Common.TargetType;
using TransferType = Confirmit.NetCore.Cati.Framework.Common.TransferType;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface ITelephonyService
    {
        Task<DialerErrorCode> Login(int companyId, int dialerId, long campaignId, int agentId, string agentName,
            AgentType agentType, string agentExtension, string userId, bool isPredictive, bool isLocal,
            IEnumerable<KeyValuePair<string, string>> agentAttributes);

        Task<DialerErrorCode> Logout(int companyId, int dialerId, long campaignId, bool isPredictive, int agentId);

        Task KillAgent(int companyId, int dialerId, long campaignId, int agentId);

        Task<DialerErrorCode> SetCampaign(int companyId, int dialerId, long campaignId, int agentId);

        Task<DialerErrorCode> SetGroups(int companyId, int dialerId, long campaignId, int agentId, int[] groups);

        Task<DialerErrorCode> GoReady(int companyId, int dialerId, long campaignId, int agentId);

        Task<DialerErrorCode> GoNotReady(int companyId, int dialerId, long campaignId, int agentId, string breakName);

        Task SendNumberToAgent(int companyId, int dialerId, long campaignId, int agentId,
            DialingMode dialingMode, int contactId, int callId, string phoneNumber, bool isRecording, string callerId, Dictionary<string, object> respondentVariables);

        Task Redial(int companyId, int dialerId, long campaignId, int agentId, int interviewId,
            int callId, string phoneNumber, bool isRecording, string callerId);

        Task Hangup(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId);

        Task CompleteCall(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId,
            bool makeAgentReady, string breakName, InterviewStatus status);

        Task SetNextInterview(int companyId, int dialerId, long campaignId, int agentId,
            InterviewStatus currentInterviewStatus, long nextCampaignId, int nextInterviewId, long nextCallId);

        Task CompletePreview(int companyId, int dialerId, long campaignId, int agentId, int interviewId,
            int callId, string phoneNumber, bool isRecording);

        Task ConnectInboundCallToAgent(int companyId, int dialerId, long campaignId, string inboundCallId,
            DialerCallInfo callInfo, AudioMessageDescriptor audioMessageDescriptor, Dictionary<string, object> respondentVariables);

        Task DropInboundCall(int companyId, int dialerId, string inboundCallId, AudioMessageDescriptor audioMessageDescriptor);

        Task TransferStart(int companyId, int dialerId, long campaignId, string transferId, int agentId,
            TransferType transferType);

        Task TransferSetTarget(int companyId, int dialerId, long campaignId, string transferId,
            TargetType targetType, string targetResource, bool borrowAgentsFromAllCampaigns);

        Task TransferSetConnectionState(int companyId, int dialerId, long campaignId, string transferId,
            ConnectionState state);

        Task TransferComplete(int companyId, int dialerId, long campaignId, string transferId);

        Task TransferCancel(int companyId, int dialerId, long campaignId, string transferId);

        Task<int> StartPlayback(int companyId, int dialerId, long campaignId, int agentId, int interviewId,
            int callId, string fileName);

        Task StopPlayback(int companyId, int dialerId, long campaignId, int agentId, int callId);

        Task PauseOrResumePlayback(int companyId, int dialerId, long campaignId, int agentId, int callId);

        Task<DialerConfigurationParameters> GetDialerConfiguration(int companyId, int dialerId);

        Task<DialerInfo> GetDialer(int companyId, int dialerId);

        Task<DialerInfo[]> GetAllDialers(int companyId);

        Task<int?> GetActiveDialerIdForSurveyAsync(int companyId, int surveyId, DialType dialType, int[] dialerIds);

        Task<RegisterAgentSoftphoneResponse> RegisterAgentSoftphone(int companyId, int dialerId, int agentId, string agentName);

        Task IvrRenderVoiceXml(int companyId, int dialerId, long campaignId, int agentId, int contactId, string voiceXml);

        Task StartCustomIvrInterview(int companyId, int dialerId, long campaignId, int agentId, int interviewId, long callId, string respondentSurveyLink);
    }
}