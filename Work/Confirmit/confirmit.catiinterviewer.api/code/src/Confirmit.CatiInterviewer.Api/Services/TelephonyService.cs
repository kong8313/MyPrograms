using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models.Dialer;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class TelephonyService : ITelephonyService
    {
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly IDialerQueries _dialerQueries;
        private readonly WebServiceRetryCaller _retryCaller;
        private readonly RefitRetryCaller _refitRetryCaller;
        private readonly IToggleSettingsProvider _toggleSettingsProvider;
        private readonly ICatiDialerClient _catiDialerClient;
        private readonly ISurveyService _surveyService;

        public TelephonyService(IMultimodeServiceFactory multimodeServiceFactory, IDialerQueries dialerQueries,
            WebServiceRetryCaller retryCaller, RefitRetryCaller refitRetryCaller,
            IToggleSettingsProvider toggleSettingsProvider, ICatiDialerClient catiDialerClient, ISurveyService surveyService)
        {
            _multimodeServiceFactory = multimodeServiceFactory;
            _dialerQueries = dialerQueries;
            _retryCaller = retryCaller;
            _refitRetryCaller = refitRetryCaller;
            _toggleSettingsProvider = toggleSettingsProvider;
            _catiDialerClient = catiDialerClient;
            _surveyService = surveyService;
        }

        private async Task<DialerErrorCode> Call(int companyId, Func<ITelephonyManagementService, Task<int>> method, string methodName)
        {
            var service = _multimodeServiceFactory.CreateTelephonyManagementService(companyId);

            return (DialerErrorCode)await _retryCaller.CallAsync(async () => await method(service),
                methodName);
        }

        private async Task<T> CallAndGetResponse<T>(Func<Task<ApiResponse<T>>> method, [CallerMemberName] string methodName = "", params DialerErrorCode[] successCodes) where T : DialerResponse
        {
            var response = await _refitRetryCaller.CallAsync(async () => await method(), "Confirmit.CatiDialer.Api", methodName);
            var result = response?.Content?.DialerErrorCode ?? DialerErrorCode.UnknownError;

            if (result == DialerErrorCode.Success || successCodes.Contains(result))
            {
                return response.Content;
            }

            throw new TelephonyException(
                $"Dialer call finished with error. Error code: {result.ToString()}", result);
        }

        private async Task<DialerErrorCode> CallAndGetErrorCode(Func<Task<ApiResponse<DialerResponse>>> method, [CallerMemberName] string methodName = "", params DialerErrorCode[] successCodes)
        {
            var response = await CallAndGetResponse(method, methodName, successCodes);

            return response.DialerErrorCode;
        }

        private async Task<DialerErrorCode> CallAndCheck(int companyId, Func<ITelephonyManagementService, Task<int>> method, [CallerMemberName] string methodName = "", params DialerErrorCode[] successCodes)
        {
            var result = await Call(companyId, method, methodName);

            if (result == DialerErrorCode.Success || successCodes.Contains(result))
            {
                return result;
            }

            throw new TelephonyException(
                $"Dialer call finished with error. Error code: {result.ToString()}", result);
        }

        public async Task<DialerErrorCode> Login(int companyId, int dialerId, long campaignId, int agentId, string agentName, AgentType agentType, string agentExtension,
            string userId, bool isPredictive, bool isLocal, IEnumerable<KeyValuePair<string, string>> agentAttributes)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(
                    async () => await _catiDialerClient.Login(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), agentName,
                        agentType, agentExtension, isPredictive, isLocal ? ResourceBindingType.Local : ResourceBindingType.PhoneNumber,
                        agentAttributes.ToArray()), successCodes: DialerErrorCode.AgentAlreadyLoggedIn);
            }

            return await CallAndCheck(companyId,
                async service => await service.Telephony_LoginAsync(dialerId, campaignId, agentId.ToString(), agentName,
                    (MultimideManagmentService.AgentType)agentType, agentExtension, userId, isPredictive, isLocal,
                    agentAttributes.ToArray()),
                successCodes: DialerErrorCode.AgentAlreadyLoggedIn);
        }

        public async Task<DialerErrorCode> Logout(int companyId, int dialerId, long campaignId, bool isPredictive, int agentId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(async () => await _catiDialerClient.Logout(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), isPredictive));
            }

            return await CallAndCheck(companyId, async service => await service.Telephony_LogoutAsync(dialerId, campaignId, isPredictive, agentId.ToString()));
        }

        public async Task KillAgent(int companyId, int dialerId, long campaignId, int agentId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetErrorCode(async () => await _catiDialerClient.KillAgent(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId)));
            }
            else
            {
                await CallAndCheck(companyId, async service => await service.Telephony_KillAgentAsync(dialerId, campaignId, agentId.ToString()));
            }
        }

        public async Task<DialerErrorCode> SetCampaign(int companyId, int dialerId, long campaignId, int agentId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(async () => await _catiDialerClient.SetCampaign(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId)),
                    // Special handling for Sytel returning WrongState when agent accepting inbound call from another survey
                    successCodes: DialerErrorCode.WrongState);
            }

            return await CallAndCheck(companyId, async service => await service.Telephony_SetCampaignAsync(dialerId, campaignId, agentId),
                // Special handling for Sytel returning WrongState when agent accepting inbound call from another survey
                successCodes: DialerErrorCode.WrongState);
        }

        public async Task<DialerErrorCode> SetGroups(int companyId, int dialerId, long campaignId, int agentId, int[] groups)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(async () => await _catiDialerClient.SetGroups(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), groups));
            }

            return await CallAndCheck(companyId, async service => await service.Telephony_SetGroupsAsync(dialerId, campaignId, agentId.ToString(), groups));
        }

        public async Task<DialerErrorCode> GoReady(int companyId, int dialerId, long campaignId, int agentId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(async () => await _catiDialerClient.GoReady(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId)),
                    successCodes: DialerErrorCode.AgentAlreadyLoggedIn);
            }

            return await CallAndCheck(companyId,
                async service => await service.Telephony_GoReadyAsync(dialerId, campaignId, agentId.ToString()),
                successCodes: DialerErrorCode.AgentAlreadyLoggedIn);
        }

        public async Task<DialerErrorCode> GoNotReady(int companyId, int dialerId, long campaignId, int agentId, string breakName)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetErrorCode(async () => await _catiDialerClient.GoNotReady(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), breakName));
            }

            return await CallAndCheck(companyId,
                async service =>
                    await service.Telephony_GoNotReadyAsync(dialerId, campaignId, agentId.ToString(), breakName));
        }

        public async Task SendNumberToAgent(int companyId, int dialerId, long campaignId, int agentId, DialingMode dialingMode, int contactId,
            int callId, string phoneNumber, bool isRecording, string callerId, Dictionary<string, object> respondentVariables)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () => await _catiDialerClient.Dial(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), contactId, callId, dialingMode,
                    phoneNumber, isRecording, callerId, respondentVariables ?? new Dictionary<string, object>()));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_SendNumberToAgentAsync(dialerId, campaignId, agentId.ToString(), (MultimideManagmentService.DialingMode)dialingMode,
                        contactId, callId, phoneNumber, isRecording, callerId, respondentVariables));
            }
        }

        public async Task Redial(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId, string phoneNumber, bool isRecording, string callerId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.Redial(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, interviewId, callId, phoneNumber, isRecording, callerId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_RedialAsync(dialerId, campaignId, agentId.ToString(), interviewId, callId, phoneNumber, isRecording, callerId));
            }
        }

        public async Task Hangup(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.Hangup(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId), interviewId, callId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_HangupAsync(dialerId, campaignId, agentId.ToString(), interviewId, callId));
            }
        }

        public async Task CompleteCall(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId, bool makeAgentReady, string breakName, InterviewStatus status)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () => await _catiDialerClient.CompleteCall(companyId, dialerId,
                    agentId, _surveyService.CampaignIdToProjectId(campaignId), interviewId, callId, makeAgentReady, breakName, status));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_CompleteCallAsync(
                        dialerId, campaignId, agentId.ToString(), makeAgentReady, breakName, GetInterviewStatus(status), interviewId, callId));
            }
        }

        public async Task SetNextInterview(
            int companyId, int dialerId, long campaignId, int agentId, InterviewStatus currentInterviewStatus, long nextCampaignId, int nextInterviewId, long nextCallId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                var currentSurveyId = _surveyService.CampaignIdToProjectId(campaignId);
                var nextSurveyId = _surveyService.CampaignIdToProjectId(nextCampaignId);
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.SetNextInterview(companyId, dialerId, currentSurveyId, agentId, nextSurveyId, nextInterviewId, nextCallId, currentInterviewStatus));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_SetNextInterviewAsync(dialerId, campaignId, agentId.ToString(),
                        GetInterviewStatus(currentInterviewStatus), nextCampaignId, nextInterviewId, nextCallId));
            }
        }

        public async Task CompletePreview(
            int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId, string phoneNumber, bool isRecording)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.CompletePreview(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, interviewId, callId, phoneNumber, isRecording));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_CompletePreviewAsync(dialerId, campaignId, agentId.ToString(), interviewId, callId, phoneNumber, isRecording));
            }
        }

        public async Task ConnectInboundCallToAgent(int companyId, int dialerId, long campaignId, string inboundCallId, DialerCallInfo callInfo,
            AudioMessageDescriptor audioMessageDescriptor, Dictionary<string, object> respondentVariables)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.ConnectInboundCallToAgent(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), inboundCallId,
                        new ConnectInboundCallToAgentParameters() {
                            CallInfo = GetCallInfo(callInfo, respondentVariables),
                            AudioMessageDescriptor = audioMessageDescriptor
                        }));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_ConnectInboundCallToAgentAsync(dialerId, campaignId, inboundCallId, GetCallInfo(callInfo, respondentVariables), GetAudioMessageDescriptor(audioMessageDescriptor)));
            }
        }

        public async Task DropInboundCall(int companyId, int dialerId, string inboundCallId, AudioMessageDescriptor audioMessageDescriptor)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.DropInboundCall(companyId, dialerId, inboundCallId,
                        new DropInboundCallParameters() {
                            AudioMessageDescriptor = audioMessageDescriptor
                        }));
            }
            else
            {
                await CallAndCheck(companyId, async service => await service.Telephony_DropInboundCallAsync(dialerId, inboundCallId, GetAudioMessageDescriptor(audioMessageDescriptor)));
            }
        }

        public async Task TransferStart(int companyId, int dialerId, long campaignId, string transferId, int agentId, TransferType transferType)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.TransferStart(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), transferId, agentId, transferType));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_TransferStartAsync(dialerId, campaignId, transferId, agentId, (MultimideManagmentService.TransferType)transferType));
            }
        }

        public async Task TransferSetTarget(int companyId, int dialerId, long campaignId, string transferId, TargetType targetType, string targetResource, bool borrowAgentsFromAllCampaigns)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.TransferSetTarget(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), transferId, targetType, targetResource, borrowAgentsFromAllCampaigns));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_TransferSetTargetAsync(dialerId, campaignId, transferId,
                        (MultimideManagmentService.TargetType)targetType, targetResource, borrowAgentsFromAllCampaigns));
            }
        }

        public async Task TransferSetConnectionState(int companyId, int dialerId, long campaignId, string transferId, ConnectionState state)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.TransferSetConnectionState(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), transferId, state));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_TransferSetConnectionStateAsync(dialerId, campaignId, transferId,
                        (MultimideManagmentService.ConnectionState)state));
            }
        }

        public async Task TransferComplete(int companyId, int dialerId, long campaignId, string transferId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.TransferComplete(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), transferId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_TransferCompleteAsync(dialerId, campaignId, transferId));
            }
        }

        public async Task TransferCancel(int companyId, int dialerId, long campaignId, string transferId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(async () =>
                    await _catiDialerClient.TransferCancel(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), transferId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_TransferCancelAsync(dialerId, campaignId, transferId));
            }
        }

        public async Task<int> StartPlayback(int companyId, int dialerId, long campaignId, int agentId, int interviewId, int callId, string fileName)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                var resp = await CallAndGetResponse(async () =>
                    await _catiDialerClient.StartPlayback(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, interviewId, callId, fileName));
                return resp?.TimeOfPlayingInSeconds ?? 0;
            }

            MultimideManagmentService.Telephony_StartPlaybackResponse result = null;
            await CallAndCheck(companyId, async service =>
            {
                result = await service.Telephony_StartPlaybackAsync(
                    new MultimideManagmentService.Telephony_StartPlaybackRequest(dialerId, campaignId, agentId.ToString(), interviewId, callId,
                        fileName));
                return result.Telephony_StartPlaybackResult;
            });

            return result?.timeOfPlayingInSeconds ?? 0;
        }

        public async Task StopPlayback(int companyId, int dialerId, long campaignId, int agentId, int callId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetErrorCode(async () =>
                    await _catiDialerClient.StopPlayback(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, callId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_StopPlaybackAsync(dialerId, campaignId, agentId.ToString(), callId));
            }
        }

        public async Task PauseOrResumePlayback(int companyId, int dialerId, long campaignId, int agentId, int callId)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetErrorCode(async () =>
                    await _catiDialerClient.PauseOrResumePlayback(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, callId));
            }
            else
            {
                await CallAndCheck(companyId,
                    async service => await service.Telephony_PauseOrResumePlaybackAsync(dialerId, campaignId, agentId.ToString(), callId));
            }
        }

        public async Task<DialerConfigurationParameters> GetDialerConfiguration(int companyId, int dialerId)
        {
            try
            {
                return await _dialerQueries.GetDialerConfigurationParameters(companyId, dialerId);
            }
            catch (Exception ex)
            {
                throw new TelephonyException($"Getting dialer configuration finished with exception: {ex}", DialerErrorCode.Exception);
            }
        }

        private MultimideManagmentService.InterviewStatus GetInterviewStatus(InterviewStatus status)
        {
            return new MultimideManagmentService.InterviewStatus {
                Code = status.Code,
                Name = status.Name
            };
        }

        private MultimideManagmentService.CallInfo GetCallInfo(DialerCallInfo callInfo, Dictionary<string, object> respondentVariables)
        {
            return new MultimideManagmentService.CallInfo {
                callId = callInfo.callId,
                interviewId = callInfo.interviewId,
                agentId = callInfo.agentId,
                diallingMode = (MultimideManagmentService.DialingMode)callInfo.diallingMode,
                isRecording = callInfo.isRecording,
                respondentVariables = respondentVariables
            };
        }

        private MultimideManagmentService.AudioMessageDescriptor GetAudioMessageDescriptor(AudioMessageDescriptor audioMessageDescriptor)
        {
            return audioMessageDescriptor == null
                ? null
                : new MultimideManagmentService.AudioMessageDescriptor() {
                    RepeatCount = audioMessageDescriptor.RepeatCount,
                    Source = audioMessageDescriptor.Source,
                    Type = (MultimideManagmentService.AudioSourceType)audioMessageDescriptor.Type
                };
        }

        public async Task<DialerInfo> GetDialer(int companyId, int dialerId)
        {
            return await _dialerQueries.GetAsync(companyId, dialerId);
        }

        public async Task<DialerInfo[]> GetAllDialers(int companyId)
        {
            return await _dialerQueries.GetAllAsync(companyId);
        }

        public async Task<int?> GetActiveDialerIdForSurveyAsync(int companyId, int surveyId, DialType dialType, int[] dialerIds)
        {
            return await _dialerQueries.GetActiveDialerIdForSurveyAsync(companyId, surveyId, dialType, dialerIds);
        }

        public async Task<RegisterAgentSoftphoneResponse> RegisterAgentSoftphone(int companyId, int dialerId, int agentId, string agentName)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                return await CallAndGetResponse(async () => await _catiDialerClient.RegisterAgentSoftphone(companyId, dialerId, agentId, agentName));
            }

            MultimideManagmentService.Telephony_RegisterAgentSoftphoneResponse response = null;
            var errorcode = await CallAndCheck(companyId, async service =>
            {
                response = await service.Telephony_RegisterAgentSoftphoneAsync(
                    new MultimideManagmentService.Telephony_RegisterAgentSoftphoneRequest(companyId, dialerId, agentId, agentName));
                return response.Telephony_RegisterAgentSoftphoneResult;
            });
            return new RegisterAgentSoftphoneResponse(errorcode) {
                Extension = response.extension,
                FrontendUrl = response.frontendUrl,
                Host = response.host,
                Login = response.login,
                Password = response.password
            };
        }

        public async Task IvrRenderVoiceXml(int companyId, int dialerId, long campaignId, int agentId, int contactId,
            string voiceXml)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(
                    async () => await _catiDialerClient.IvrRenderVoiceXml(companyId, dialerId, agentId, _surveyService.CampaignIdToProjectId(campaignId),
                        new RenderVoiceXmlParameters() { VoiceXml = voiceXml }));
            }
            else
            {
                var service = _multimodeServiceFactory.CreateTelephonyManagementService(companyId);
                await _retryCaller.CallAsync(async () =>
                    await service.Telephony_IvrRenderVoiceXmlAsync(companyId, dialerId, campaignId, agentId, contactId, voiceXml));
            }
        }

        public async Task StartCustomIvrInterview(int companyId, int dialerId, long campaignId, int agentId, int interviewId, long callId,
            string respondentSurveyLink)
        {
            var useNewDialerApi = _toggleSettingsProvider.GetUseNewDialerApiEnabled(companyId);
            if (useNewDialerApi)
            {
                await CallAndGetResponse(
                    async () => await _catiDialerClient.StartCustomIvrInterview(companyId, dialerId, _surveyService.CampaignIdToProjectId(campaignId), agentId, interviewId, callId, respondentSurveyLink));
            }
            else
            {
                var service = _multimodeServiceFactory.CreateTelephonyManagementService(companyId);
                await _retryCaller.CallAsync(async () =>
                    await service.Telephony_StartCustomIvrInterviewAsync(dialerId, campaignId, agentId.ToString(), interviewId, callId, respondentSurveyLink));
            }
        }
    }
}