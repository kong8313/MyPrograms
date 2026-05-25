using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args;
using MultimideManagmentService;
using DialingMode = MultimideManagmentService.DialingMode;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryTelephonyManagementService : ITelephonyManagementService
    {
        private readonly TestContext _context;
        private readonly DialerSimulator _simulator;

        public MemoryTelephonyManagementService(TestContext context, DialerSimulator simulator)
        {
            _context = context;
            _simulator = simulator;
        }

        public async Task<int> Telephony_LoginAsync(int dialerId, long campaignId, string agentId, string agentName, AgentType agentType,
            string agentExtension, string userId, bool isPredictive, bool isLocal, KeyValuePair<string, string>[] agentAttributes)
        {
            return await _simulator.Login.ExecuteAsync(new LoginArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                AgentName = agentName,
                AgentType = agentType,
                AgentExtension = agentExtension,
                UserId = userId,
                IsPredictive = isPredictive,
                IsLocal = isLocal,
                AgentAttributes = agentAttributes
            });
        }

        public async Task<int> Telephony_LogoutAsync(int dialerId, long campaignId, bool isPredictive, string agentId)
        {
            return await _simulator.Logout.ExecuteAsync(new LogoutArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                IsPredictive = isPredictive,
                AgentId = agentId,
            });
        }

        public async Task<int> Telephony_KillAgentAsync(int dialerId, long campaignId, string agentId)
        {
            return await _simulator.KillAgent.ExecuteAsync(new KillAgentArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
            });
        }

        public async Task<int> Telephony_SetCampaignAsync(int dialerId, long campaignId, int agentId)
        {
            return await _simulator.SetCampaign.ExecuteAsync(new SetCampaignArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
            });
        }

        public async Task<int> Telephony_SetGroupsAsync(int dialerId, long campaignId, string agentId, int[] groups)
        {
            return await _simulator.SetGroups.ExecuteAsync(new SetGroupsArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                Groups = groups
            });
        }

        public async Task<int> Telephony_GoReadyAsync(int dialerId, long campaignId, string agentId)
        {
            return await _simulator.GoReady.ExecuteAsync(new GoReadyArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
            });
        }

        public async Task<int> Telephony_GoNotReadyAsync(int dialerId, long campaignId, string agentId, string breakName)
        {
            return await _simulator.GoNotReady.ExecuteAsync(new GoNotReadyArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                BreakName = breakName
            });
        }

        public async Task<int> Telephony_SendNumberToAgentAsync(int dialerId, long campaignId, string agentId, DialingMode dialingMode,
            int contactId, int callId, string phoneNumber, bool isRecording, string callerId, Dictionary<string, object> respondentVariables)
        {
            return await _simulator.SendNumberToAgent.ExecuteAsync(new SendNumberToAgentArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                DialingMode = dialingMode,
                ContactId = contactId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording,
                CallerId = callerId,
                RespondentVariables = respondentVariables
            });
        }

        public async Task<int> Telephony_SendNumberToAgentExAsync(int dialerId, long campaignId, string agentId, DialingMode dialingMode,
            int contactId, int callId, string phoneNumber, int callAgingTimeout, bool isRecording)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Telephony_RedialAsync(int dialerId, long campaignId, string agentId, int contactId, int callId, string phoneNumber,
            bool isRecording, string callerId)
        {
            return await _simulator.Redial.ExecuteAsync(new RedialArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                ContactId = contactId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording,
                CallerId = callerId,
            });
        }

        public async Task<int> Telephony_HangupAsync(int dialerId, long campaignId, string agentId, int interviewId, long callId)
        {
            return await _simulator.Hangup.ExecuteAsync(new HangupArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                InterviewId = interviewId,
                CallId = callId
            });
        }

        public async Task<int> Telephony_CompleteCallAsync(int dialerId, long campaignId, string agentId, bool makeAgentReady, string breakName,
            InterviewStatus status, int interviewId, long callId)
        {
            return await _simulator.CompleteCall.ExecuteAsync(new CompleteCallArgs()
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                BreakName = breakName,
                MakeAgentReady = makeAgentReady,
                InterviewStatusCode = status.Code,
                InterviewStatusName = status.Name,
                InterviewId = interviewId,
                CallId = callId
            });
        }

        public async Task<int> Telephony_SetNextInterviewAsync(int dialerId, long campaignId, string agentId,
            InterviewStatus currentInterviewStatus, long nextCampaignId, int nextInterviewId, long nextCallId)
        {
            return await _simulator.SetNextInterview.ExecuteAsync(new SetNextInterviewArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                CurrentInterviewStatusCode = currentInterviewStatus.Code,
                CurrentInterviewStatusName = currentInterviewStatus.Name,
                NextCampaignId = nextCampaignId,
                NextInterviewId = nextInterviewId,
                NextCallId = nextCallId
            });
        }

        public async Task<int> Telephony_StopMonitorAsync(int dialerId, string sessionId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Telephony_CompletePreviewAsync(int dialerId, long campaignId, string agentId, int contactId, int callId,
            string phoneNumber, bool isRecording)
        {
            return await _simulator.CompletePreview.ExecuteAsync(new CompletePreviewArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                ContactId = contactId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording
            });
        }

        public async Task<int> Telephony_ConnectInboundCallToAgentAsync(int dialerId, long campaignId, string inboundCallId, CallInfo callInfo,
            AudioMessageDescriptor audioMessageDescriptor)
        {
            return await _simulator.ConnectInboundCallToAgent.ExecuteAsync(new ConnectInboundCallToAgentArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                InboundCallId = inboundCallId,
                CallInfo = callInfo,
                AudioMessageDescriptor = audioMessageDescriptor
            });
        }

        public async Task<int> Telephony_DropInboundCallAsync(int dialerId, string inboundCallId,
            AudioMessageDescriptor audioMessageDescriptor)
        {
            return await _simulator.DropInboundCall.ExecuteAsync(new DropInboundCallArgs
            {
                DialerId = dialerId,
                InboundCallId = inboundCallId,
                AudioMessageDescriptor = audioMessageDescriptor
            });
        }

        public async Task<int> Telephony_TransferStartAsync(int dialerId, long campaignId, string transferId, int agentId,
            TransferType transferType)
        {
            return await _simulator.TransferStart.ExecuteAsync(new TransferStartArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                TransferId = transferId,
                AgentId = agentId,
                TransferType = transferType
            });
        }

        public async Task<int> Telephony_TransferSetTargetAsync(int dialerId, long campaignId, string transferId, TargetType targetType,
            string targetResource, bool borrowAgentsFromAllCampaigns)
        {
            return await _simulator.TransferSetTarget.ExecuteAsync(new TransferSetTargetArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                TransferId = transferId,
                TargetType = targetType,
                TargetResource = targetResource,
                BorrowAgentsFromAllCampaigns = borrowAgentsFromAllCampaigns
            });
        }

        public async Task<int> Telephony_TransferSetConnectionStateAsync(int dialerId, long campaignId, string transferId, ConnectionState state)
        {
            return await _simulator.TransferSetConnectionState.ExecuteAsync(new TransferSetConnectionStateArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                TransferId = transferId,
                State = state
            });
        }

        public async Task<int> Telephony_TransferCompleteAsync(int dialerId, long campaignId, string transferId)
        {
            return await _simulator.TransferComplete.ExecuteAsync(new TransferCompleteArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                TransferId = transferId
            });
        }

        public async Task<int> Telephony_TransferCancelAsync(int dialerId, long campaignId, string transferId)
        {
            return await _simulator.TransferCancel.ExecuteAsync(new TransferCancelArgs
            {
                DialerId = dialerId,
                CampaignId = campaignId,
                TransferId = transferId
            });
        }

        public async Task<Telephony_StartPlaybackResponse> Telephony_StartPlaybackAsync(Telephony_StartPlaybackRequest request)
        {
            return await _simulator.StartPlayback.ExecuteAsync(new StartPlaybackArgs
            {
                DialerId = request.dialerId,
                CampaignId = request.campaignId,
                InterviewId = request.interviewId,
                CallId = request.callId,
                FileName = request.fileName
            });
        }

        public async Task<int> Telephony_StopPlaybackAsync(int dialerId, long campaignId, string agentId, int callId)
        {
            return await _simulator.StopPlayback.ExecuteAsync(0);
        }

        public async Task<int> Telephony_PauseOrResumePlaybackAsync(int dialerId, long campaignId, string agentId, int callId)
        {
            return await _simulator.PauseOrResumePlayback.ExecuteAsync(0);
        }
        
        public async Task<int> Telephony_IvrRenderVoiceXmlAsync(int companyId, int dialerId, long campaignId, int agentId, int contactId,
            string voiceXml)
        {
            throw new NotImplementedException();
        }

        private Confirmit.NetCore.Cati.TestFramework.Data.Dialer GetDialer(int dialerId)
        {
            return _context.Dialers.SingleOrDefault(x => x.Value.Id == dialerId).Value?.Data ??
                   throw new Exception($"Dialer with Id = {dialerId} not found");
        }

        public async Task<Telephony_RegisterAgentSoftphoneResponse> Telephony_RegisterAgentSoftphoneAsync(Telephony_RegisterAgentSoftphoneRequest request)
        {
            return await _simulator.RegisterAgentSoftphone.ExecuteAsync(new RegisterAgentSoftphoneArgs
            {
                DialerId = request.dialerId,
                CompanyId = request.companyId,
                AgentId = request.agentId,
                AgentName = request.agentName,
            });
        }

        public async Task<int> Telephony_StartCustomIvrInterviewAsync(int dialerId, long campaignId, string agentId, int interviewId, long callId, string respondentSurveyLink)
        {
            return await _simulator.StartCustomIvrInterview.ExecuteAsync(new StartCustomIvrInterviewArgs() {
                DialerId = dialerId,
                CampaignId = campaignId,
                AgentId = agentId,
                InterviewId = interviewId,
                CallId = callId,
                RespondentSurveyLink = respondentSurveyLink
            });
        }
    }
}
