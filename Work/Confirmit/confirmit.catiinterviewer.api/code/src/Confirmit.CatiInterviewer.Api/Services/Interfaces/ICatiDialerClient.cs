using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.DAL.Models.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces;

[Headers(@"Accept: application/json")]
public interface ICatiDialerClient
{
    [Post("/call/hangup")]
    Task<ApiResponse<DialerResponse>> Hangup(
        int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId);

    [Post("/call/completecall")]
    Task<ApiResponse<DialerResponse>> CompleteCall(
        int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId, bool makeAgentReady,
        string breakName, [Body] InterviewStatus interviewStatus);

    [Post("/call/sendnumbertoagent")]
    Task<ApiResponse<DialerResponse>> Dial(
        int companyId, int dialerId, int agentId, string surveyId, int interviewId, int callId, DialingMode dialingMode, string phoneNumber, bool isRecording, string callerId, [Body] Dictionary<string, object> respondentVariables);

    [Post("/call/redial")]
    Task<ApiResponse<DialerResponse>> Redial(int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId,
        string phoneNumber, bool isRecording, string callerId);

    [Post("/call/completepreview")]
    Task<ApiResponse<DialerResponse>> CompletePreview(
        int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId, string phoneNumber, bool isRecording);

    [Post("/call/setnextinterview")]
    Task<ApiResponse<DialerResponse>> SetNextInterview(
        int companyId, int dialerId, string currentSurveyId, int agentId, string nextSurveyId, int nextInterviewId, long nextCallId, [Body] InterviewStatus currentInterviewStatus);


    [Post("/agent/registeragentsoftphone")]
    Task<ApiResponse<RegisterAgentSoftphoneResponse>> RegisterAgentSoftphone(
        int companyId, int dialerId, int agentId, string agentName);

    [Post("/agent/login")]
    Task<ApiResponse<DialerResponse>> Login(
        int companyId, int dialerId, int agentId, string surveyId, string agentName, AgentType agentType,
        string agentConnectionString, bool isPredictive, ResourceBindingType resourceBindingType,
        [Body] IEnumerable<KeyValuePair<string, string>> agentAttributes);

    [Post("/agent/logout")]
    Task<ApiResponse<DialerResponse>> Logout(
        int companyId, int dialerId, int agentId, string surveyId, bool isPredictive);

    [Post("/agent/killagent")]
    Task<ApiResponse<DialerResponse>> KillAgent(
        int companyId, int dialerId, int agentId, string surveyId);

    [Post("/agent/setcampaign")]
    Task<ApiResponse<DialerResponse>> SetCampaign(
        int companyId, int dialerId, int agentId, string surveyId);

    [Post("/agent/setgroups")]
    Task<ApiResponse<DialerResponse>> SetGroups(
        int companyId, int dialerId, int agentId, string surveyId, [Body] int[] agentGroups);

    [Post("/agent/goready")]
    Task<ApiResponse<DialerResponse>> GoReady(
        int companyId, int dialerId, int agentId, string surveyId);

    [Post("/agent/gonotready")]
    Task<ApiResponse<DialerResponse>> GoNotReady(
        int companyId, int dialerId, int agentId, string surveyId, string breakName);

    [Post("/inboundcall/connectinboundcalltoagent")]
    Task<ApiResponse<DialerResponse>> ConnectInboundCallToAgent(int companyId, int dialerId, string surveyId, string inboundCallId,
        [Body] ConnectInboundCallToAgentParameters parameters);

    [Post("/inboundcall/dropinboundcall")]
    Task<ApiResponse<DialerResponse>> DropInboundCall(int companyId, int dialerId, string inboundCallId,
        [Body] DropInboundCallParameters parameters);

    [Post("/transfer/transferstart")]
    Task<ApiResponse<DialerResponse>> TransferStart(
        int companyId, int dialerId, string surveyId, string transferId, int agentId, TransferType transferType);

    [Post("/transfer/transfersettarget")]
    Task<ApiResponse<DialerResponse>> TransferSetTarget(
        int companyId, int dialerId, string surveyId, string transferId, TargetType targetType, string targetResource, bool borrowAgentsFromAllCampaigns);

    [Post("/transfer/transfersetconnectionstate")]
    Task<ApiResponse<DialerResponse>> TransferSetConnectionState(
        int companyId, int dialerId, string surveyId, string transferId, ConnectionState state);

    [Post("/transfer/transfercomplete")]
    Task<ApiResponse<DialerResponse>> TransferComplete(int companyId, int dialerId, string surveyId, string transferId);

    [Post("/transfer/transfercancel")]
    Task<ApiResponse<DialerResponse>> TransferCancel(int companyId, int dialerId, string surveyId, string transferId);

    [Post("/audioplayback/startplayback")]
    Task<ApiResponse<StartPlaybackResponse>> StartPlayback(int companyId, int dialerId, string surveyId, int agentId, int interviewId, int callId, string fileName);

    [Post("/audioplayback/stopplayback")]
    Task<ApiResponse<DialerResponse>> StopPlayback(int companyId, int dialerId, string surveyId, int agentId, int callId);

    [Post("/audioplayback/pauseorresumeplayback")]
    Task<ApiResponse<DialerResponse>> PauseOrResumePlayback(int companyId, int dialerId, string surveyId, int agentId, int callId);

    [Post("/ivr/ivrrendervoicexml")]
    Task<ApiResponse<DialerResponse>> IvrRenderVoiceXml(int companyId, int dialerId, int agentId, string surveyId, [Body] RenderVoiceXmlParameters voiceXml);

    [Post("/ivr/startcustomivrinterview")]
    Task<ApiResponse<DialerResponse>> StartCustomIvrInterview(int companyId, int dialerId, string surveyId, int agentId, int interviewId, long callId, string respondentSurveyLink);
}