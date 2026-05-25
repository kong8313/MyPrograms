using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.DAL.Models.Dialer;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class MemoryCatiDialerClient : ICatiDialerClient
{
    private readonly TestContext _context;
    private readonly DialerSimulator _simulator;

    public MemoryCatiDialerClient(TestContext context, DialerSimulator simulator)
    {
        _context = context;
        _simulator = simulator;
    }

    public async Task<ApiResponse<DialerResponse>> Hangup(int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId)
    {
        return CreateDialerResponse(
            await _simulator.Hangup.ExecuteAsync(new HangupArgs {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString()
            }));
    }

    public async Task<ApiResponse<DialerResponse>> CompleteCall(int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId,
        bool makeAgentReady, string breakName, InterviewStatus status)
    {
        return CreateDialerResponse(
            await _simulator.CompleteCall.ExecuteAsync(new CompleteCallArgs {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                BreakName = breakName,
                MakeAgentReady = makeAgentReady,
                InterviewStatusCode = status.Code,
                InterviewStatusName = status.Name
            }));
    }

    public async Task<ApiResponse<DialerResponse>> Dial(int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId, DialingMode dialingMode, string phoneNumber, bool isRecording, string callerId, Dictionary<string, object> respondentVariables)
    {
        return CreateDialerResponse(
            await _simulator.SendNumberToAgent.ExecuteAsync(new SendNumberToAgentArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                DialingMode = (MultimideManagmentService.DialingMode)dialingMode,
                ContactId = interviewId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording,
                CallerId = callerId,
                RespondentVariables = respondentVariables
            }));
    }

    public async Task<ApiResponse<DialerResponse>> Redial(int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId, string phoneNumber, bool isRecording, string callerId)
    {
        return CreateDialerResponse(
            await _simulator.Redial.ExecuteAsync(new RedialArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                ContactId = interviewId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording,
                CallerId = callerId,
            }));
    }

    public async Task<ApiResponse<DialerResponse>> CompletePreview(int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId, string phoneNumber, bool isRecording)
    {
        return CreateDialerResponse(
            await _simulator.CompletePreview.ExecuteAsync(new CompletePreviewArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                ContactId = interviewId,
                CallId = callId,
                PhoneNumber = phoneNumber,
                IsRecording = isRecording
            }));
    }

    public async Task<ApiResponse<DialerResponse>> SetNextInterview(int companyId, int dialerId, string currentSurveyId, int agentId, string nextSurveyId, int nextInterviewId, long nextCallId, InterviewStatus currentInterviewStatus)
    {
        return CreateDialerResponse(
            await _simulator.SetNextInterview.ExecuteAsync(new SetNextInterviewArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(currentSurveyId),
                AgentId = agentId.ToString(),
                NextCallId = nextCallId,
                NextCampaignId = SurveyIdToCampaignId(nextSurveyId),
                NextInterviewId = nextInterviewId,
                CurrentInterviewStatusCode = currentInterviewStatus.Code,
                CurrentInterviewStatusName = currentInterviewStatus.Name
            }));
    }

    public async Task<ApiResponse<RegisterAgentSoftphoneResponse>> RegisterAgentSoftphone(int companyId, int dialerId, int agentId, string agentName)
    {
        var resp = await _simulator.RegisterAgentSoftphone.ExecuteAsync(new RegisterAgentSoftphoneArgs {
            DialerId = dialerId,
            CompanyId = companyId,
            AgentId = agentId,
            AgentName = agentName,
        });

        var dialerResponse = new RegisterAgentSoftphoneResponse((DialerErrorCode)resp.Telephony_RegisterAgentSoftphoneResult) {
            Extension = resp.extension,
            FrontendUrl = resp.frontendUrl,
            Host = resp.host,
            Login = resp.login,
            Password = resp.password
        };

        var apiResponse = new ApiResponse<RegisterAgentSoftphoneResponse>(new HttpResponseMessage(HttpStatusCode.OK), dialerResponse, new RefitSettings());
        return apiResponse;
    }

    public async Task<ApiResponse<DialerResponse>> Login(int companyId, int dialerId, int agentId, string surveyId, string agentName, AgentType agentType, string agentConnectionString, bool isPredictive, ResourceBindingType resourceBindingType, IEnumerable<KeyValuePair<string, string>> agentAttributes)
    {
        return CreateDialerResponse(
            await _simulator.Login.ExecuteAsync(new LoginArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                AgentName = agentName,
                AgentType = (MultimideManagmentService.AgentType)agentType,
                AgentExtension = agentConnectionString,
                UserId = null,
                IsPredictive = isPredictive,
                IsLocal = resourceBindingType == ResourceBindingType.Local,
                AgentAttributes = agentAttributes.ToArray()
            }));
    }

    public async Task<ApiResponse<DialerResponse>> Logout(int companyId, int dialerId, int agentId, string surveyId, bool isPredictive)
    {
        return CreateDialerResponse(await _simulator.Logout.ExecuteAsync(new LogoutArgs() {
            DialerId = dialerId,
            CampaignId = SurveyIdToCampaignId(surveyId),
            IsPredictive = isPredictive,
            AgentId = agentId.ToString(),
        }));
    }

    public async Task<ApiResponse<DialerResponse>> KillAgent(int companyId, int dialerId, int agentId, string surveyId)
    {
        return CreateDialerResponse(await _simulator.KillAgent.ExecuteAsync(new KillAgentArgs() {
            DialerId = dialerId,
            CampaignId = SurveyIdToCampaignId(surveyId),
            AgentId = agentId.ToString(),
        }));
    }

    public async Task<ApiResponse<DialerResponse>> SetCampaign(int companyId, int dialerId, int agentId, string surveyId)
    {
        return CreateDialerResponse(
            await _simulator.SetCampaign.ExecuteAsync(new SetCampaignArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId,
            }));
    }

    public async Task<ApiResponse<DialerResponse>> SetGroups(int companyId, int dialerId, int agentId, string surveyId, int[] agentGroups)
    {
        return CreateDialerResponse(
            await _simulator.SetGroups.ExecuteAsync(new SetGroupsArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                Groups = agentGroups
            }));
    }

    public async Task<ApiResponse<DialerResponse>> GoReady(int companyId, int dialerId, int agentId, string surveyId)
    {
        return CreateDialerResponse(
            await _simulator.GoReady.ExecuteAsync(new GoReadyArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
            }));
    }

    public async Task<ApiResponse<DialerResponse>> GoNotReady(int companyId, int dialerId, int agentId, string surveyId, string breakName)
    {
        return CreateDialerResponse(
            await _simulator.GoNotReady.ExecuteAsync(new GoNotReadyArgs {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                AgentId = agentId.ToString(),
                BreakName = breakName
            }));
    }

    public async Task<ApiResponse<DialerResponse>> ConnectInboundCallToAgent(int companyId, int dialerId, string surveyId, string inboundCallId, ConnectInboundCallToAgentParameters parameters)
    {
        return CreateDialerResponse(
            await _simulator.ConnectInboundCallToAgent.ExecuteAsync(new ConnectInboundCallToAgentArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                CallInfo = parameters.CallInfo,
                AudioMessageDescriptor = parameters.AudioMessageDescriptor == null
                    ? null
                    : new MultimideManagmentService.AudioMessageDescriptor() {
                        RepeatCount = parameters.AudioMessageDescriptor.RepeatCount,
                        Source = parameters.AudioMessageDescriptor.Source,
                        Type = (MultimideManagmentService.AudioSourceType)parameters.AudioMessageDescriptor.Type
                    },
                InboundCallId = inboundCallId
            }));
    }

    public async Task<ApiResponse<DialerResponse>> DropInboundCall(int companyId, int dialerId, string inboundCallId, DropInboundCallParameters parameters)
    {
        return CreateDialerResponse(
            await _simulator.DropInboundCall.ExecuteAsync(new DropInboundCallArgs() {
                DialerId = dialerId,
                AudioMessageDescriptor = parameters.AudioMessageDescriptor == null
                    ? null
                    : new MultimideManagmentService.AudioMessageDescriptor() {
                        RepeatCount = parameters.AudioMessageDescriptor.RepeatCount,
                        Source = parameters.AudioMessageDescriptor.Source,
                        Type = (MultimideManagmentService.AudioSourceType)parameters.AudioMessageDescriptor.Type
                    },
                InboundCallId = inboundCallId,
            }));
    }

    public async Task<ApiResponse<DialerResponse>> TransferStart(int companyId, int dialerId, string surveyId, string transferId, int agentId, TransferType transferType)
    {
        return CreateDialerResponse(
            await _simulator.TransferStart.ExecuteAsync(new TransferStartArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                TransferId = transferId,
                AgentId = agentId,
                TransferType = (MultimideManagmentService.TransferType)transferType
            }));
    }

    public async Task<ApiResponse<DialerResponse>> TransferSetTarget(int companyId, int dialerId, string surveyId, string transferId, TargetType targetType, string targetResource, bool borrowAgentsFromAllCampaigns)
    {
        return CreateDialerResponse(
            await _simulator.TransferSetTarget.ExecuteAsync(new TransferSetTargetArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                TransferId = transferId,
                TargetType = (MultimideManagmentService.TargetType)targetType,
                TargetResource = targetResource,
                BorrowAgentsFromAllCampaigns = borrowAgentsFromAllCampaigns
            }));
    }

    public async Task<ApiResponse<DialerResponse>> TransferSetConnectionState(int companyId, int dialerId, string surveyId, string transferId, ConnectionState state)
    {
        return CreateDialerResponse(
            await _simulator.TransferSetConnectionState.ExecuteAsync(new TransferSetConnectionStateArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                TransferId = transferId,
                State = (MultimideManagmentService.ConnectionState)state
            }));
    }

    public async Task<ApiResponse<DialerResponse>> TransferComplete(int companyId, int dialerId, string surveyId, string transferId)
    {
        return CreateDialerResponse(
            await _simulator.TransferComplete.ExecuteAsync(new TransferCompleteArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                TransferId = transferId
            }));
    }

    public async Task<ApiResponse<DialerResponse>> TransferCancel(int companyId, int dialerId, string surveyId, string transferId)
    {
        return CreateDialerResponse(
            await _simulator.TransferCancel.ExecuteAsync(new TransferCancelArgs() {
                DialerId = dialerId,
                CampaignId = SurveyIdToCampaignId(surveyId),
                TransferId = transferId
            }));
    }

    public async Task<ApiResponse<StartPlaybackResponse>> StartPlayback(int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId, string fileName)
    {
        var dialerResponse = await _simulator.StartPlayback.ExecuteAsync(new StartPlaybackArgs() {
            DialerId = dialerId,
            CampaignId = SurveyIdToCampaignId(surveyId),
            CallId = callId,
            FileName = fileName,
            InterviewId = interviewId
        });
        var resp = new StartPlaybackResponse((DialerErrorCode)dialerResponse.Telephony_StartPlaybackResult) {
            TimeOfPlayingInSeconds = dialerResponse.timeOfPlayingInSeconds
        };

        var apiResponse = new ApiResponse<StartPlaybackResponse>(new HttpResponseMessage(HttpStatusCode.OK), resp, new RefitSettings());
        return apiResponse;
    }

    public async Task<ApiResponse<DialerResponse>> StopPlayback(int companyId, int dialerId, string surveyId, int agentId, int callId)
    {
        return CreateDialerResponse(await _simulator.StopPlayback.ExecuteAsync(agentId));
    }

    public async Task<ApiResponse<DialerResponse>> PauseOrResumePlayback(int companyId, int dialerId, string surveyId, int agentId, int callId)
    {
        return CreateDialerResponse(await _simulator.PauseOrResumePlayback.ExecuteAsync(agentId));
    }

    public async Task<ApiResponse<DialerResponse>> IvrRenderVoiceXml(int companyId, int dialerId, int agentId, string surveyId, RenderVoiceXmlParameters voiceXml)
    {
        return CreateDialerResponse((int)DialerErrorCode.Success);
    }

    public async Task<ApiResponse<DialerResponse>> StartCustomIvrInterview(int companyId, int dialerId, string surveyId, int agentId, int interviewId, long callId, string respondentSurveyLink)
    {
        return CreateDialerResponse(await _simulator.StartCustomIvrInterview.ExecuteAsync(new StartCustomIvrInterviewArgs() {
            DialerId = dialerId,
            CompanyId = companyId,
            CampaignId = SurveyIdToCampaignId(surveyId),
            AgentId = agentId.ToString(),
            CallId = callId,
            InterviewId = interviewId,
            RespondentSurveyLink = respondentSurveyLink
        }));
    }

    private long SurveyIdToCampaignId(string surveyId)
    {
        return Convert.ToInt64(surveyId.Substring(1));
    }

    private ApiResponse<DialerResponse> CreateDialerResponse(int dialerErrorCode)
    {
        var dialerResponse = new DialerResponse((DialerErrorCode)dialerErrorCode);
        return new ApiResponse<DialerResponse>(new HttpResponseMessage(HttpStatusCode.OK), dialerResponse, new RefitSettings());
    }
}