using System;
using System.Globalization;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ConnectionState = Confirmit.NetCore.Cati.Framework.Common.ConnectionState;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class ActiveDialService : IActiveDialService
    {
        private readonly IActiveDialQueries _activeDialQueries;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly ISurveyQueries _surveyQueries;
        private readonly IInterviewService _interviewService;
        private readonly ILogger<ActiveDialService> _logger;
        private readonly NotificationService _notificationService;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly WebServiceRetryCaller _webServiceRetryCaller;
        private readonly RespondentVariablesService _respondentVariablesService;
        
        public ActiveDialService(IActiveDialQueries activeDialQueries,
            DispatcherFactory dispatcherFactory,
            ISurveyQueries surveyQueries,
            IInterviewService interviewService,
            ILogger<ActiveDialService> logger,
            NotificationService notificationService,
            IMultimodeServiceFactory multimodeServiceFactory, 
            WebServiceRetryCaller webServiceRetryCaller, 
            RespondentVariablesService respondentVariablesService)
        {
            _activeDialQueries = activeDialQueries;
            _dispatcherFactory = dispatcherFactory;
            _surveyQueries = surveyQueries;
            _interviewService = interviewService;
            _logger = logger;
            _notificationService = notificationService;
            _multimodeServiceFactory = multimodeServiceFactory;
            _webServiceRetryCaller = webServiceRetryCaller;
            _respondentVariablesService = respondentVariablesService;
        }

        public async Task<ActiveDial> CreateOutboundCall(int companyId, int dialerId, long campaignId, InterviewInfo interview, string telephoneNumber, int callId)
        {
            var dial = new ActiveDial()
            {
                Type = CallTypes.Outbound,
                DialerId = dialerId,
                DialerTelephoneNumber = interview.ExtensionNumber,
                RespondentTelephoneNumber = telephoneNumber,
                State = DialState.Dialing,
                InitialSurveyId = interview.SurveyId,
                SurveyId = interview.SurveyId,
                CampaignId = campaignId,
                InterviewId = interview.InterviewId,
                CallId = callId
            };

            return await _activeDialQueries.Insert(companyId, dial);
        }

        public async Task<ActiveDial> GetByCallId(int companyId, int callId)
        {
            return await _activeDialQueries.TryGetByCallId(companyId, callId);
        }

        public async Task Dial(int companyId, int personId, ActiveDial dial,
            DialerConfiguration dialer, SurveyInfo survey, InterviewInfo interview, CallInfo call,
            string telephoneNumber)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            if (dial != null)
            {
                if (!IsPendingInbound(dial) && !IsPendingTransfer(dial))
                {
                    await DeleteAndDetachDialIfNeeded(dispatcher, dial, CallCompleteStatus.DropByRespondent);
                    dial = null;
                }
            }

            if (dial == null)
            {
                dial = await CreateOutboundCall(companyId, dialer.DialerId, survey.CampaignId, interview,
                    telephoneNumber, call.Id);

                await AttachDial(dispatcher, dial);
            }

            await ConnectDialToAgent(companyId, dial, personId, survey, interview, dialer.DialType, dispatcher);
        }

        public async Task Redial(int companyId, int personId, long campaignId, ActiveDial dial, ConsoleTelephonyState state, bool isWholeInterviewRecordingEnabled, InterviewInfo interview, string telephoneNumber)
        {
            var dispatcher = GetDispatcher(companyId, personId);
            await DeleteAndDetachDialIfNeeded(dispatcher, dial, CallCompleteStatus.DropByRespondent);

            dial = await CreateOutboundCall(companyId, state.Dialer.DialerId, campaignId, interview, telephoneNumber, state.CallId.Value);

            await AttachDial(dispatcher, dial);

            await dispatcher.TelephonyService.Redial(
                companyId,
                state.Dialer.DialerId,
                campaignId,
                personId,
                interview.InterviewId,
                state.CallId.Value,
                telephoneNumber,
                isWholeInterviewRecordingEnabled,
                // It was decided to keep the name of ExtensionNumber field but to use it for storing Caller ID
                interview.ExtensionNumber);
        }

        public async Task SetNextInterview(int companyId, int personId, long campaignId, ActiveDial dial, InterviewStatus status, CallInfo call)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            await dispatcher.TelephonyService.SetNextInterview(
                companyId,
                dial.DialerId,
                dial.CampaignId,
                dial.MainPersonId,
                status,
                campaignId,
                call.InterviewId,
                call.Id);

            dial.SurveyId = call.SurveyId;
            dial.CampaignId = campaignId;
            dial.InterviewId = call.InterviewId;
            dial.CallId = call.Id;

            await _activeDialQueries.Update(companyId, dial);
        }

        public async Task Hangup(int companyId, int personId, long campaignId, int interviewId, int callId, ConsoleTelephonyState state)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            var dial = await _activeDialQueries.TryGetByCallId(companyId, state.CallId ?? 0);
            if (dial != null)
            {
                await DeleteAndDetachDialIfNeeded(dispatcher, dial, CallCompleteStatus.CompleteByConsole);
            }

            // ADSToDo
            //task.CallConnectionState = (byte)CallConnectionState.Disconnected;
            await dispatcher.TelephonyService.Hangup(
                companyId,
                state.Dialer.DialerId,
                campaignId,
                personId,
                interviewId,
                callId);
        }

        public async Task KillAgent(int companyId, long campaignId, int personId, ConsoleTelephonyState state)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            if (state.CallId.HasValue)
            {
                var dial = await _activeDialQueries.TryGetByCallId(companyId, state.CallId.Value);
                if (dial != null)
                {
                    await DeleteAndDetachDialIfNeeded(dispatcher, dial, CallCompleteStatus.Terminated);
                }
            }

            await dispatcher.TelephonyService.KillAgent(
                companyId,
                state.Dialer.DialerId,
                campaignId,
                personId);
        }

        public async Task CompleteCall(int companyId, int personId, ConsoleTelephonyState state, int dialerId, long campaignId, int agentId,
            int interviewId, int? callId, bool makeAgentReady, string breakName, InterviewStatus status,
            CallCompleteStatus callCompleteStatus)
        {
            var dispatcher = GetDispatcher(companyId, personId);
            
            try
            {
                await dispatcher.TelephonyService.CompleteCall(
                    companyId,
                    dialerId,
                    campaignId,
                    agentId,
                    interviewId,
                    callId ?? 0,
                    makeAgentReady,
                    breakName,
                    status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during execution of CompleteCall.");
            }

            if (callId.HasValue)
            {
                var dial = await _activeDialQueries.TryGetByCallId(companyId, callId.Value);

                if (dial?.MainPersonId == agentId)
                {
                    switch (dial.State)
                    {
                        case DialState.Transferring:
                            try
                            {
                                await dispatcher.TelephonyService.TransferCancel(companyId, dial.DialerId, dial.CampaignId, dial.TransferId);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error during execution of TransferCancel in CompleteCall cleanup.");
                            }
                            break;
                        case DialState.Pending when dial.Type == CallTypes.Inbound && dial.InboundCallId != null:
                            try
                            {
                                await dispatcher.TelephonyService.DropInboundCall(companyId, dial.DialerId, dial.InboundCallId, null);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error during execution of DropInboundCall in CompleteCall cleanup.");
                            }
                            break;

                    }

                    await _activeDialQueries.Delete(companyId, dial.Id, callCompleteStatus);
                }
            }

            if (state != null)
            {
                await RaiseChangeDialAttachmentEvent(dispatcher, null);
            }
        }

        public async Task TransferStart(int companyId, int personId, ActiveDial dial, TransferType transferType, ConsoleTransferState consoleTransferState)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            dial.TransferId = $"{dial.CallId}-{Guid.NewGuid()}";
            dial.Type = CallTypes.Transfer;
            dial.State = DialState.Transferring;
            dial.TransferType = transferType;
            dial.JsonTransferState = JsonSerializer.Serialize(consoleTransferState);

            await _activeDialQueries.Update(companyId, dial);

            await dispatcher.TelephonyService.TransferStart(companyId, dial.DialerId, dial.CampaignId, dial.TransferId, dial.MainPersonId, transferType);
        }

        public async Task TransferSetConnectionState(int companyId, int personId, ActiveDial dial, ConnectionState connectionState)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            await dispatcher.TelephonyService.TransferSetConnectionState(companyId, dial.DialerId, dial.CampaignId, dial.TransferId, connectionState);
        }

        public async Task TransferSetTarget(int companyId, ActiveDial dial, TargetType targetType, string resource,
            bool borrowAgentsFromAllCampaigns, IDispatcher dispatcher)
        {
            await dispatcher.TelephonyService.TransferSetTarget(companyId, dial.DialerId, dial.CampaignId,
                dial.TransferId, targetType, resource, borrowAgentsFromAllCampaigns);
        }

        public async Task TransferComplete(int companyId, int personId, ActiveDial dial)
        {
            var dispatcher = GetDispatcher(companyId, personId);
            var transferId = dial.TransferId;

            if (dial.TransferType == null) return;

            switch (dial.TransferType)
            {
                case TransferType.ExternalCold:
                case TransferType.ExternalWarm:
                    await DeleteAndDetachDialIfNeeded(dispatcher, dial, CallCompleteStatus.CompleteByConsole);
                    await dispatcher.TelephonyService.TransferComplete(companyId, dial.DialerId, dial.CampaignId,
                        dial.TransferId);
                    break;
                case TransferType.InternalCold:
                case TransferType.InternalWarm:
                    dial.MainPersonId = 0;
                    await _activeDialQueries.Update(companyId, dial);
                    break;
                default:
                    throw new Exception("Unknown Transfer type");
            }

            _notificationService.ProcessTransferFinishNotification(companyId, dial.SurveyId, dial.InterviewId, transferId);
            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);
            await _webServiceRetryCaller.CallAsync(
                async () => await supervisorService.ForceCallDeliveryAsync(), 
                nameof(supervisorService.ForceCallDeliveryAsync));

        }

        public async Task TransferCancel(int companyId, int personId, ActiveDial dial)
        {
            var dispatcher = GetDispatcher(companyId, personId);
            var transferId = dial.TransferId;

            dial.Type = CallTypes.Outbound;
            dial.State = DialState.Connected;
            dial.TransferId = null;
            dial.JsonTransferState = null;
            dial.TransferType = null;
            dial.TransferType = null;
            await _activeDialQueries.Update(companyId, dial);

            await dispatcher.TelephonyService.TransferCancel(companyId, dial.DialerId, dial.CampaignId, transferId);

            _notificationService.ProcessTransferFinishNotification(companyId, dial.SurveyId, dial.InterviewId, transferId);
            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);
            await _webServiceRetryCaller.CallAsync(
                async () => await supervisorService.ForceCallDeliveryAsync(),
                nameof(supervisorService.ForceCallDeliveryAsync));
        }

        public async Task<ActiveDial> CreateOutboundCall(int companyId, int dialerId, string projectId, long campaignId, long callId)
        {
            using (new ExecutionTimeLogger())
            {
                var survey = await _surveyQueries.GetAsync(companyId, projectId);
                var call = await _interviewService.GetCallAsync(companyId, (int)callId);
                var interview = await _interviewService.GetInterviewAsync(companyId, call.SurveyId, call.InterviewId);

                if (interview == null)
                {
                    throw new Exception(
                        $"Interview {call.InterviewId} for call {callId} in survey {survey.ProjectId} not found.");
                }

                return await CreateOutboundCall(companyId, dialerId, campaignId, interview, interview.PhoneNumber,
                    (int)callId);
            }
        }

        public ConnectionState GetInitialConnectionState(TransferType transferType)
        {
            switch (transferType)
            {
                case TransferType.InternalCold:
                case TransferType.ExternalCold:
                    return ConnectionState.TargetToRespondent;
                case TransferType.InternalWarm:
                case TransferType.ExternalWarm:
                    return ConnectionState.InitiatorToTarget;
                default:
                    throw new Exception($"Unsupported transfer type '{transferType}'.");
            }
        }

        public async Task TransferConfirm(int companyId, int personId, ActiveDial dial)
        {
            var dispatcher = GetDispatcher(companyId, personId);
            if (dial.MainPersonId != 0)
            {
                throw new Exception($"Active dial doesn't ready to be completed, because the dial is owned by PID={dial.MainPersonId}");
            }

            dial.MainPersonId = personId;
            dial.State = DialState.Connected;
            await _activeDialQueries.Update(companyId, dial);

            await dispatcher.TelephonyService.TransferComplete(companyId, dial.DialerId, dial.CampaignId, dial.TransferId);
        }

        public async Task SetTransferState(int companyId, ActiveDial dial, string jsonTransferState)
        {
            dial.JsonTransferState = jsonTransferState;
            await _activeDialQueries.Update(companyId, dial);
        }

        public static bool IsTransferReadyToComplete(ActiveDial dial, string transferId)
        {
            return dial.State == DialState.Transferring &&
                   dial.TransferId == transferId &&
                   dial.MainPersonId == 0;
        }

        public static bool IsDialOwned(int personId, ActiveDial dial, string transferId)
        {
            return transferId == null ||
                   dial.State == DialState.Transferring &&
                   dial.TransferId == transferId &&
                   (dial.MainPersonId == 0 || dial.MainPersonId == personId);
        }

        public bool IsPendingInbound(ActiveDial dial)
        {
            if (dial.Type != CallTypes.Inbound)
                return false;

            switch (dial.State)
            {
                case DialState.Pending:
                case DialState.Queueing:
                    return true;
                default:
                    return false;
            }
        }

        public bool IsPendingTransfer(ActiveDial dial)
        {
            if (dial.Type != CallTypes.Transfer)
                return false;

            switch (dial.State)
            {
                case DialState.Transferring:
                    return true;
                default:
                    return false;
            }
        }

        public bool IsPendingOutbound(ActiveDial dial)
        {
            if (dial.Type != (byte)CallTypes.Outbound)
                return false;

            switch (dial.State)
            {
                case DialState.Queueing:
                case DialState.Dialing:
                    return true;
                default:
                    return false;
            }
        }

        private async Task ConnectDialToAgent(int companyId, ActiveDial dial, int personId, SurveyInfo survey,
            InterviewInfo interview, DialType dialType, IDispatcher dispatcher)
        {
            var surveyDialingMode = DialingModeService.GetDialingMode(survey, null, dialType);
            switch (surveyDialingMode)
            {
                case DialingMode.Preview:
                case DialingMode.Automatic:
                    if (IsPendingInbound(dial))
                    {
                        var call = new DialerCallInfo
                        {
                            interviewId = dial.InterviewId,
                            callId = dial.CallId,
                            isRecording = survey.IsWholeInterviewRecordingEnabled,
                            agentId = personId,
                            diallingMode = DialingMode.Manual
                        };
                        
                        var respondentVariables = await _respondentVariablesService.GetVariablesToSendToDialer(companyId, survey.ProjectId, dial.InterviewId);
                        await dispatcher.TelephonyService.ConnectInboundCallToAgent(
                            companyId,
                            dial.DialerId,
                            dial.CampaignId,
                            dial.InboundCallId,
                            call,
                            null,
                            respondentVariables);
                    }
                    else if (IsPendingOutbound(dial))
                    {
                        var respondentVariables = await _respondentVariablesService.GetVariablesToSendToDialer(companyId, survey.ProjectId, dial.InterviewId);
                        await dispatcher.TelephonyService.SendNumberToAgent(
                            companyId,
                            dial.DialerId,
                            dial.CampaignId,
                            personId,
                            //(!)We implement Fusion OPEN(=PREVIEW) dialing (DIALLING_MODE_OPEN)
                            //(!)via MN progressive. It's by design. So here we use DIALLING_MODE_PROGRESSIVE independent of Fusion dial mode.
                            DialingMode.Automatic,
                            dial.InterviewId,
                            dial.CallId,
                            dial.RespondentTelephoneNumber,
                            survey.IsWholeInterviewRecordingEnabled,
                            // It was decided to keep the name of ExtensionNumber field but to use it for storing Caller ID
                            dial.DialerTelephoneNumber,
                            respondentVariables);
                    }
                    else if (IsPendingTransfer(dial))
                    {
                        await TransferSetTarget(companyId, dial, TargetType.Agent,
                            personId.ToString(CultureInfo.InvariantCulture), false, dispatcher);
                    }

                    break;
                case DialingMode.Predictive:
                    if (IsPendingInbound(dial) || IsPendingOutbound(dial) || IsPendingTransfer(dial))
                    {
                        await dispatcher.TelephonyService.CompletePreview(
                            companyId,
                            dial.DialerId,
                            dial.CampaignId,
                            personId,
                            dial.InterviewId,
                            dial.CallId,
                            dial.RespondentTelephoneNumber,
                            survey.IsWholeInterviewRecordingEnabled);
                    }

                    break;
                default:
                    throw new Exception($"Can't connect dial to agent, because active dial has wrong state: {dial}");
            }
        }

        public async Task OnDialNotifyOutcome(int companyId, int personId, ActiveDial dial, CallOutcomeData callOutcomeData)
        {
            var dispatcher = GetDispatcher(companyId, personId);

            if (dial != null)
            {
                dial.DialerCallerId = callOutcomeData.DialerCallerId;
                dial.RingTime = callOutcomeData.RingTime;
                dial.JsonCallOutcomeMetadata = callOutcomeData.CallOutcomeMetadata != null ? JsonConvert.SerializeObject(callOutcomeData.CallOutcomeMetadata) : null;
                dial.DialerCallOutcome = callOutcomeData.DialerCallOutcome;
            }

            if (callOutcomeData.DialerCallOutcome == CallOutcome.Connected)
            {
                await AttachDial(dispatcher, dial);

                switch (dial.Type)
                {
                    case CallTypes.Inbound:
                    case CallTypes.Outbound:
                        dial.State = DialState.Connected;
                        if (dial.AnswerTime == null)
                            dial.AnswerTime = dispatcher.TimeService.GetUtcNow();
                        await _activeDialQueries.Update(companyId, dial);
                        break;
                    case CallTypes.Transfer:
                        break;
                }

                if (dial.Type == CallTypes.Inbound)
                {
                    await _activeDialQueries.CreateInboundDialHistory(companyId, dial, DialOperationType.ConnectedToAgent);
                }

                return;
            }

            if (dial != null)
                await RaiseChangeDialAttachmentEvent(dispatcher, dial);

            var callCompleteStatus = callOutcomeData.DialerCallOutcome == CallOutcome.DroppedByRespondent ? CallCompleteStatus.DropByRespondent : CallCompleteStatus.NotConnected;
            await DeleteAndDetachDialIfNeeded(dispatcher, dial, callCompleteStatus, callOutcomeData);
            
            if (callOutcomeData.DialerCallOutcome == CallOutcome.DroppedByRespondent && dial?.Type == CallTypes.Inbound)
            {
                await _activeDialQueries.CreateInboundDialHistory(companyId, dial, DialOperationType.DropByRespondent);
            }
        }

        private async Task DeleteAndDetachDialIfNeeded(IDispatcher dispatcher, ActiveDial dial, CallCompleteStatus callCompleteStatus, CallOutcomeData callOutcomeData = null)
        {
            await RaiseChangeDialAttachmentEvent(dispatcher, null);

            if (dial != null)
            {
                await _activeDialQueries.Delete(dispatcher.CompanyId, dial.Id, callCompleteStatus, callOutcomeData);
            }
        }

        private static async Task RaiseChangeDialAttachmentEvent(IDispatcher dispatcher, ActiveDial dial)
        {
            var evt = new ChangeDialAttachmentEvent()
            {
                ActiveDial = dial
            };

            await dispatcher.RaiseEventAsync(evt);
        }

        public async Task AttachDial(IDispatcher dispatcher, ActiveDial dial)
        {
            await RaiseChangeDialAttachmentEvent(dispatcher, dial);

            if (dial.Type != CallTypes.Transfer && dial.MainPersonId == 0)
            {
                dial.MainPersonId = dispatcher.PersonId;
                await _activeDialQueries.Update(dispatcher.CompanyId, dial);
            }
        }

        private IDispatcher GetDispatcher(int companyId, int personId)
        {
            return _dispatcherFactory.Create(companyId, personId);
        }
    }
}
