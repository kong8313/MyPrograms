using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.Security.Crypto.Web.NetStandard;
using Microsoft.Extensions.Logging;
using OperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class InterviewingOperationController : BaseOperationController<InterviewingOperationController.State>
    {
        private readonly CallOutcome[] SuccessCallAttemptOutcomes = new CallOutcome[]
        {
            CallOutcome.Connected,
        };
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState, IStateWithSurveyInfo, IStateWithInterviewInfo
        {
            public SurveyInfo Survey { get; set; }
            public CallInfo Call { get; set; }
            public CallTypes CallType { get; set; }
            public InterviewInfo Interview { get; set; }
            public string InterviewUrl { get; set; }
            public LanguageInfo Language { get; set; }
            public int RecordingId { get; set; }
            public RespondentTimezoneInfo RespondentTimezoneInfo { get; set; }
            public DateTime StartTime { get; set; }
            public RecordingController.State Recording { get; set; }
            public bool Reviewing { get; set; }
            public AppointmentInfo Appointment { get; set; }
            public int? LinkedInterviewSessionId { get; set; }
            public ConsoleOperationState SubOperation { get; set; }
            public DialConnectionState TelephoneConnection { get; set; }
            public bool IsLinkedInterview { get; set; }
            public string CurrentSoundFile { get; set; }
            public IEnumerable<LanguageInfo> SurveyLanguages { get; set; }
            public CallOutcome CallOutcome { get; set; }
            public bool ChangingAgentStateInProgress { get; set; }
            public IvrSubmitEvent IvrSubmitEvent { get; set; }
        }

        public class StartEvent : IActivityLoggableEvent
        {
            public DeliveredInterviewInfo Data { get; }

            public StartEvent(DeliveredInterviewInfo data)
            {
                Data = data;
            }

            public int ActivityEventTypeId => ActivityEventType.InterviewStarted;
            public string ActivityEventName => ActivityEventNames.InterviewStarted;

            public Dictionary<string, string> GetActivityDetails()
            {
                var details = new Dictionary<string, string>();
                if (Data?.Call != null)
                {
                    details["CallId"] = Data.Call.Id.ToString();
                    details["DialType"] = Data.Call.DialType.ToString();
                }
                return details;
            }
        }

        public class CompletedEvent : IEvent
        {
            public CompleteInterviewData CompleteInterviewData { get; set; }

            public CompletedEvent(CompleteInterviewData completeInterviewData)
            {
                CompleteInterviewData = completeInterviewData;
            }
        }

        public class FailedEvent : IEvent
        {
            public DialerErrorCode TelephonyError { get; }

            public FailedEvent(DialerErrorCode telephonyError)
            {
                TelephonyError = telephonyError;
            }
        }

        public class TelephonyErrorEvent : IEvent
        {
            public DialerErrorCode ErrorCode { get; }

            public TelephonyErrorEvent(DialerErrorCode errorCode)
            {
                ErrorCode = errorCode;
            }
        }
        
        public class TelephoneConnectionStateChangedEvent : IEvent
        {
            public DialConnectionState CallConnectionState { get; }
            public DialConnectionState PreviousCallConnectionState { get; }

            public TelephoneConnectionStateChangedEvent(DialConnectionState previousCallConnectionState, DialConnectionState callConnectionState)
            {
                CallConnectionState = callConnectionState;
                PreviousCallConnectionState = previousCallConnectionState;
            }
        }

        public class HangupCompletedEvent : IEvent { }

        public static OperationStarter<State> Create(DeliveredInterviewInfo data)
        {
            return new OperationStarter<State>(new StartEvent(data));
        }

        public InterviewingOperationController() : base(OperationType.Interviewing)
        {

        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            new RecordingController().Reduce(state, operation.Recording, evt, scheduler);
            new InterviewPlaybackController().Reduce(state, operation, evt, scheduler);

            if (operation.SubOperation != null)
            {
                ConsoleWorkflowController.Controllers.Get(operation.SubOperation.Type).Reduce(state, operation.SubOperation, evt, scheduler);
            }

            var previousCallConnectionState = operation.TelephoneConnection;
            switch (evt)
            {
                case StartEvent e:
                    operation.Survey = e.Data.Survey;
                    operation.Call = e.Data.Call;
                    operation.Interview = e.Data.Interview;
                    operation.RecordingId = e.Data.RecordingId;
                    operation.Language = e.Data.Language;
                    operation.RespondentTimezoneInfo = e.Data.RespondentTimezoneInfo;
                    operation.StartTime = scheduler.GetUtcNow();
                    operation.Recording = RecordingController.Create(e.Data.Survey, e.Data.Interview, e.Data.RecordingId, scheduler);
                    operation.CallType = e.Data.ActiveDial?.Type ?? CallTypes.Outbound;
                    operation.TelephoneConnection = e.Data.TelephoneConnection ?? (e.Data.CallOutcome == CallOutcome.Connected ? DialConnectionState.Connected : DialConnectionState.NotConnectedYet);
                    operation.LinkedInterviewSessionId = state.Task.LinkedInterviewSessionId;
                    operation.IsLinkedInterview = state.Task.LinkedInterviewSessionId != null;
                    operation.SurveyLanguages = e.Data.SurveyLanguages;
                    operation.CallOutcome = e.Data.CallOutcome;

                    var isTransferStart = e.Data.ActiveDial?.TransferId != null;

                    operation.InterviewUrl = isTransferStart ? InterviewUrlBuilder.BuildContinueInterviewUrl(e.Data.InterviewUrl, operation.Language.Id) : e.Data.InterviewUrl;

                    if (isTransferStart)
                    {
                        operation.SubOperation = IncomingTransferOperationController.Create(e.Data).Start(scheduler);
                    }
                    else if (state.Person.IsIvrAgent())
                    {
                        scheduler.Schedule("StartIvrInterview", dispatcher => StartIvrInterview(state, dispatcher, operation));  
                    }
                    break;
                case CompleteInterviewEvent e:
                    var operationType = operation.SubOperation switch
                    {
                        IncomingTransferOperationController.State _ => CompleteInterviewOperationType.TransferCancel,
                        OutgoingTransferOperationController.State _ => CompleteInterviewOperationType.TransferComplete,
                        _ => CompleteInterviewOperationType.Interview
                    };

                    scheduler.Schedule(new CompletedEvent(new CompleteInterviewData
                    {
                        OperationType = operationType,
                        Survey = operation.Survey,
                        Call = operation.Call,
                        Interview = operation.Interview,
                        Appointment = operation.Appointment,
                        Its = e.Its,
                        LinkedInterviewSessionId = operation.LinkedInterviewSessionId,
                        InterviewStartTime = operation.StartTime,
                        InterviewUrl = operation.InterviewUrl,
                        Language = operation.Language,
                        RecordingId = operation.RecordingId,
                        CallOutcome = operation.CallOutcome,
                        TelephoneConnection = operation.TelephoneConnection,
                    }));
                    break;
                case OpenendReviewEvent _:
                    operation.Reviewing = true;

                    operation.InterviewUrl =
                        InterviewUrlBuilder.BuildReviewUrl(operation.InterviewUrl, operation.Language.Id);

                    //TODO Cancel transfer if need

                    //Hangup if need
                    if (state.Telephony.Dialer != null && operation.TelephoneConnection.IsInConnect())
                        scheduler.Schedule(new HangupEvent());
                    break;
                case SetInterviewLanguageEvent e:
                    operation.Language = operation.SurveyLanguages.Single(x => x.Id == e.InterviewLanguageId);
                    operation.InterviewUrl = InterviewUrlBuilder.SetLanguageInUrl(operation.InterviewUrl, operation.Language.Id);
                    break;
                case UpdateAppointmentEvent e:
                    operation.Appointment = e.Appointment;
                    break;
                case CommitInterviewStartEvent _:
                    operation.InterviewUrl = InterviewUrlBuilder.BuildContinueInterviewUrl(operation.InterviewUrl, operation.Language.Id);
                    break;

                case IncomingTransferOperationController.CompletedEvent e:
                    operation.TelephoneConnection = DialConnectionState.Connected;
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    break;
                case IncomingTransferOperationController.CanceledEvent e:
                    scheduler.Schedule(new CompleteInterviewEvent()
                    { Its = (int)CallOutcome.CanceledTransfer });
                    break;
                case IncomingTransferOperationController.FailedEvent e:
                    scheduler.Schedule(new FailedEvent(e.TelephonyError));
                    break;

                case DialEvent e:
                    if (operation.SubOperation == null)
                    {
                        operation.SubOperation = DialOperationController.Create(new DialInfo
                        {
                            PhoneNumber = e.PhoneNumber,
                            DialingText = e.DialingText,
                            Call = operation.Call,
                            Survey = operation.Survey,
                            Interview = operation.Interview
                        }).Start(scheduler);
                        operation.TelephoneConnection = DialConnectionState.Connecting;
                    }
                    break;
                case DialOperationController.CompletedEvent e:
                    operation.TelephoneConnection = e.CallOutcome.IsCallConnected()
                        ? DialConnectionState.Connected
                        : DialConnectionState.Disconnected;
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    operation.CallOutcome = e.CallOutcome;
                    break;
                case DialOperationController.FailedEvent e:
                    scheduler.Schedule(new FailedEvent(e.TelephonyError));
                    operation.TelephoneConnection = DialConnectionState.Disconnected;
                    break;

                case RedialEvent e:
                    if (operation.SubOperation == null)
                    {
                        operation.SubOperation = RedialOperationController.Create(new DialInfo
                        {
                            PhoneNumber = !string.IsNullOrWhiteSpace(e.PhoneNumber) ? e.PhoneNumber : operation.Interview.PhoneNumber,
                            Call = operation.Call,
                            Survey = operation.Survey,
                            Interview = operation.Interview
                        }).Start(scheduler);
                        operation.TelephoneConnection = DialConnectionState.Connecting;
                    }
                    break;
                case RedialOperationController.CompletedEvent e:
                    operation.TelephoneConnection = e.CallOutcome.IsCallConnected()
                        ? DialConnectionState.Connected
                        : DialConnectionState.Disconnected;
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    operation.CallOutcome = e.CallOutcome;
                    break;
                case RedialOperationController.FailedEvent e:
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    operation.TelephoneConnection = e.DialState;
                    scheduler.Schedule(MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId));
                    break;

                case TransferStartEvent e:
                    if (operation.SubOperation == null)
                    {
                        operation.SubOperation = OutgoingTransferOperationController.Create(operation.Survey, operation.Call, operation.Interview, new TransferOptions()
                        {
                            Type = e.Type,
                            Resource = e.Resource,
                            Initiator = e.Initiator
                        }).Start(scheduler);
                    }
                    break;
                case OutgoingTransferOperationController.FailedEvent e:
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    scheduler.Schedule(e.Message);
                    break;
                case OutgoingTransferOperationController.CanceledEvent e:
                    operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                    if (state.Person.IsIvrAgent() && operation.IvrSubmitEvent != null)
                    {
                        scheduler.Schedule("HandleIvrSubmit", dispatcher => HandleIvrSubmit(state, operation, dispatcher, operation.IvrSubmitEvent));
                    }
                    break;
                case OutgoingTransferOperationController.CompletedEvent e:
                    switch (e.Options.Type)
                    {
                        case TransferType.InternalCold:
                        case TransferType.InternalWarm:
                            scheduler.Schedule(new CompleteInterviewEvent()
                            { Its = (int)CallOutcome.InternalTransfer });
                            break;
                        case TransferType.ExternalCold:
                        case TransferType.ExternalWarm:
                            operation.TelephoneConnection = DialConnectionState.Disconnected;
                            operation.SubOperation = ResultOperationController.Create(e).Start(scheduler);
                            break;
                    }
                    break;
                case ResultOperationController.CompletedEvent _:
                    operation.SubOperation = null;
                    break;
                case HangupEvent _:
                    if (HangupNeeded(operation))
                    {
                        scheduler.Schedule("Hangup", dispatcher => Hangup(state, operation, dispatcher));
                    }
                    break;
                case HangupCompletedEvent _:
                    operation.TelephoneConnection = DialConnectionState.Disconnected;
                    break;
                case TelephonyErrorEvent e:
                    state.Message = MessageFactory.CreateTelephonyProblemError(e.ErrorCode, state.Telephony.StationId);
                    break;

                case CallDroppedByRespondentEvent e when e.IsCurrentCall(state, operation.Call.Id, operation.Survey.CampaignId):
                    operation.TelephoneConnection = DialConnectionState.Disconnected;
                    if (state.Person.IsIvrAgent())
                    {
                        scheduler.Schedule(new CompleteInterviewEvent() { Its = (int)CallOutcome.DroppedByRespondent });
                    }
                    break;
                case IvrSubmitEvent e:
                    scheduler.Schedule("HandleIvrSubmit", dispatcher => HandleIvrSubmit(state, operation, dispatcher, e));
                    break;
                case IvrTransferStartedEvent e:
                    operation.IvrSubmitEvent = e.IvrSubmitEvent;
                    break;
                case IvrTransferConfirmEvent:
                    scheduler.Schedule("StartIvrInterview", dispatcher => StartIvrInterview(state, dispatcher, operation));
                    break;
                case CustomIvrInterviewEndEvent e:
                    scheduler.Schedule("HandleCustomIvrInterviewEnd", dispatcher => HandleCustomIvrInterviewEnd(state, operation, dispatcher, e));
                    break;
                
                case IOperationCancelingIntentEvent e:
                    if (state.Settings.SendGoNotReadyImmediately && state.Telephony.IsPredictive && !operation.ChangingAgentStateInProgress)
                    {
                        if (e.Active)
                        {
                            if (state.Telephony.IsAgentAvailableForInterviewing)
                            {
                                operation.ChangingAgentStateInProgress = true;
                                scheduler.Schedule("ChangeAgentState", dispatcher => ChangeAgentState(dispatcher, state, operation, false));
                            }
                        }
                        else
                        {
                            if (!state.Telephony.IsAgentAvailableForInterviewing && !HasIntent(state))
                            {
                                operation.ChangingAgentStateInProgress = true;
                                scheduler.Schedule("ChangeAgentState", dispatcher => ChangeAgentState(dispatcher, state, operation, true));
                            }
                        }
                    }
                    break;
                case AgentStateEvent e:
                    if (state.Settings.SendGoNotReadyImmediately && state.Telephony.IsPredictive)
                    {
                        switch (e.AgentState)
                        {
                            case AgentState.READY:
                                operation.ChangingAgentStateInProgress = false;
                                if (HasIntent(state))
                                {
                                    // Intent changed after last agentState update so need to run again
                                    operation.ChangingAgentStateInProgress = true;
                                    scheduler.Schedule("ChangeAgentState", dispatcher => ChangeAgentState(dispatcher, state, operation, false));
                                }
                                break;
                            case AgentState.NOTREADY:
                                operation.ChangingAgentStateInProgress = false;
                                if (!HasIntent(state))
                                {
                                    // Intent changed after last agentState update so need to run again
                                    operation.ChangingAgentStateInProgress = true;
                                    scheduler.Schedule("ChangeAgentState", dispatcher => ChangeAgentState(dispatcher, state, operation, true));
                                }
                                break;
                        }
                    }
                    break;
            }

            if (previousCallConnectionState != operation.TelephoneConnection)
            {
                scheduler.Schedule(new TelephoneConnectionStateChangedEvent(previousCallConnectionState, operation.TelephoneConnection));
            }
        }

        private async Task StartIvrInterview(ConsoleState state, IDispatcher dispatcher, State operation)
        {
            var isCustomIvrSupported =
                await dispatcher.DialerService.DoesDialerSupportCustomIvrPipeline(state.Person.CompanyId,
                    state.Telephony.Dialer.DialerId);
            if (isCustomIvrSupported)
            {
                await dispatcher.TelephonyService.StartCustomIvrInterview(state.Person.CompanyId, state.Telephony.Dialer.DialerId, operation.Survey.CampaignId, state.Person.Id, operation.Interview.InterviewId, operation.Call.Id, operation.InterviewUrl);
            }
            else
            {
                await ProcessVoiceXmlInitialPage(state, dispatcher, operation);
            }
        }

        private async Task HandleCustomIvrInterviewEnd(ConsoleState state, State operation, IDispatcher dispatcher, CustomIvrInterviewEndEvent customIvrInterviewEndEvent)
        {
            try
            {
                if (operation.Survey.CampaignId != customIvrInterviewEndEvent.CampaignId ||
                    customIvrInterviewEndEvent.InterviewId != operation.Interview.InterviewId)
                {
                    dispatcher.Logger.LogWarning(
                        $"Got CustomIvrInterviewEndEvent from different interview. Current survey campaignId={operation.Survey.CampaignId}, current interview id={operation.Interview.InterviewId}, survey campaignId from event={customIvrInterviewEndEvent.CampaignId}, interview id from event={customIvrInterviewEndEvent.InterviewId}.");
                    return;
                }

                // For custom ivr pipeline we can only assume to increment call attempt number or not in the end of interview
                // Because dialer will return CallOutcome.Connected initially for any call outcome
                if (!SuccessCallAttemptOutcomes.Contains(customIvrInterviewEndEvent.CallOutcome))
                {
                    await dispatcher.InterviewService.IncrementCallAttemptCount(operation.Survey, operation.Interview);
                }

                if (customIvrInterviewEndEvent.CallOutcome == CallOutcome.Connected)
                {
                    var (its, status) = await dispatcher.InterviewService.GetItsAndStatusFromSurvey(operation.Survey.ProjectId, customIvrInterviewEndEvent.InterviewId);
                  
                    await dispatcher.RaiseEventAsync(new CompleteInterviewEvent(){ Its = string.IsNullOrEmpty(status) || status.Equals("incomplete", StringComparison.OrdinalIgnoreCase) ? (int)CallOutcome.DroppedByRespondent : GetCorrectIts(its?.ToString(), status)});
                }
                else
                {
                    await dispatcher.RaiseEventAsync(new CompleteInterviewEvent(){Its = (int)customIvrInterviewEndEvent.CallOutcome});
                }
            }
            catch (Exception ex)
            {
                dispatcher.Logger.LogError(ex, $"Exception occured during HandleCustomIvrInterviewEnd: ${customIvrInterviewEndEvent.Description}");
                await dispatcher.RaiseEventAsync(new CompleteInterviewEvent(){Its = (int)CallOutcome.Error});
            }
        }

        private async Task HandleIvrSubmit(ConsoleState state, State operation, IDispatcher dispatcher, IvrSubmitEvent ivrEvent)
        {
            try
            {
                int? interviewId = dispatcher.IvrVariablesProvider.GetInterviewId(ivrEvent.Variables);
                if (operation.Survey.CampaignId != ivrEvent.CampaignId ||
                    interviewId != operation.Interview.InterviewId)
                {
                    dispatcher.Logger.LogWarning(
                        $"Got voice xml page from different interview. Current survey campaignId={operation.Survey.CampaignId}, current interview id={operation.Interview.InterviewId}, survey campaignId from voice xml={ivrEvent.CampaignId}, interview id from voice xml={interviewId}.");
                    return;
                }

                var voiceXmlPagePostModel =
                    await GetVoiceXmlPagePostModel(state, dispatcher, operation, false, ivrEvent.Variables);
                var page = dispatcher.VoiceXmlService.RenderPage(voiceXmlPagePostModel, false);

                await ProcessVoiceXmlPage(state, dispatcher, operation, page);
            }
            catch (Exception ex)
            {
                dispatcher.Logger.LogError(ex, $"Exception occured during HandleIvrSubmitEvent: ${ivrEvent.Description}");
                await dispatcher.RaiseEventAsync(new CompleteInterviewEvent(){Its = (int)CallOutcome.Error});
            }
        }

        private async Task ProcessVoiceXmlInitialPage(ConsoleState state, IDispatcher dispatcher, State operation)
        {
            try
            {
                var voiceXmlPagePostModel = await GetVoiceXmlPagePostModel(state, dispatcher, operation, true,
                        Array.Empty<KeyValuePair<string, string>>());
                var page = dispatcher.VoiceXmlService.RenderPage(voiceXmlPagePostModel, true);

                await ProcessVoiceXmlPage(state, dispatcher, operation, page);
            }
            catch (Exception ex)
            {
                dispatcher.Logger.LogError(ex, "Exception occured during ProcessVoiceXmlInitialPage");
                await dispatcher.RaiseEventAsync(new CompleteInterviewEvent(){Its = (int)CallOutcome.Error});
            }
        }

        private async Task<VoiceXmlPagePostModel> GetVoiceXmlPagePostModel(ConsoleState state, IDispatcher dispatcher, State operation, bool setSid, KeyValuePair<string, string>[] variables)
        {
            var voiceXmlPagePostModel = new VoiceXmlPagePostModel()
            {
                CompanyId = state.Person.CompanyId,
                ProjectId = operation.Survey.ProjectId,
                InterviewId = operation.Interview.InterviewId,
                CallId = operation.Call.Id,
                InterviewerId = state.Person.Id,
                Sid = setSid ? dispatcher.MachineKeyEncryptor.Encrypt(DataProtection.All,
                    $"r&{operation.Interview.InterviewId}&s&{operation.Interview.SID.TrimEnd()}&__channel&cati") : null,
                Variables = dispatcher.IvrVariablesProvider.ConvertToIvrVariables(variables),
                SettingsModel = new SettingsModel()
                {
                    Beep = Convert.ToBoolean(
                        dispatcher.ConfigurationService.GetSetting("Ivr.Beep", state.Person.CompanyId, "False")),
                    DtmfTerm = Convert.ToBoolean(
                        dispatcher.ConfigurationService.GetSetting("Ivr.DtmfTerm", state.Person.CompanyId, "False")),
                    FinalSilence =
                        Convert.ToInt32(dispatcher.ConfigurationService.GetSetting("Ivr.FinalSilence", state.Person.CompanyId)),
                    MaxTime =
                        Convert.ToInt32(dispatcher.ConfigurationService.GetSetting("Ivr.MaxTime", state.Person.CompanyId)),
                    TermChar = dispatcher.ConfigurationService.GetSetting("Ivr.TermChar", state.Person.CompanyId),
                    RecordType = dispatcher.ConfigurationService.GetSetting("Ivr.RecordType", state.Person.CompanyId),
                    LanguageSpecificSettings = await GetLanguageSpecificSettingsModel(dispatcher, state.Person.CompanyId)
                }
            };
            return voiceXmlPagePostModel;
        }

        private async Task ProcessVoiceXmlPage(ConsoleState state, IDispatcher dispatcher, State operation, VoiceXmlPageModel page)
        {
            if(page.TransferConfiguration != null)
            {
                var transferVariables = dispatcher.VoiceXmlService.GetVariablesFromVoiceXml(page.VoiceXml);
                var ivrSubmitEvent = new IvrSubmitEvent(state.Telephony.Dialer.DialerId, operation.Survey.CampaignId, state.Person.Id, transferVariables);
                await dispatcher.RaiseEventAsync(new IvrTransferStartedEvent { IvrSubmitEvent = ivrSubmitEvent });
                
                var options = new TransferStartEvent
                {
                    Type = MapToTransferType(page.TransferConfiguration.Type),
                    Initiator = TransferInitiator.Script,
                    Resource = page.TransferConfiguration.TransferTarget
                };
                
                await dispatcher.RaiseEventAsync(options);
                
                if (options.Type == TransferType.InternalCold ||
                    options.Type == TransferType.ExternalCold)
                {
                    await dispatcher.RaiseEventAsync(new CompleteInterviewEvent { Its = (int)CallOutcome.InternalTransfer });
                }
            }
            else if (!page.IsLastPage)
            {
                await dispatcher.TelephonyService.IvrRenderVoiceXml(
                    state.Person.CompanyId,
                    state.Telephony.Dialer.DialerId,
                    operation.Survey.CampaignId,
                    state.Person.Id, 
                    operation.Interview.InterviewId,
                    page.VoiceXml);
            }
            else
            {
                var its = GetCorrectIts(page.Its, page.Status);

                await dispatcher.RaiseEventAsync(new CompleteInterviewEvent { Its = its });
            }
        }

        private static int GetCorrectIts(string its, string status)
        {
            var isItsCorrect = int.TryParse(its, out var itsInt);
            if (!isItsCorrect)
            {
                itsInt = (int)CallOutcome.Error;
                if (status.Equals("complete", StringComparison.OrdinalIgnoreCase))
                {
                    itsInt = (int)CallOutcome.Completed;
                }
                else if (status.Equals("screened", StringComparison.OrdinalIgnoreCase))
                {
                    itsInt = (int)CallOutcome.Screened;
                }
                else if (status.Equals("quotafull", StringComparison.OrdinalIgnoreCase))
                {
                    itsInt = (int)CallOutcome.QuotaFail;
                }
            }

            return itsInt;
        }

        private static TransferType MapToTransferType(CatiCallTransferType catiType)
        {
            return catiType switch
            {
                CatiCallTransferType.InternalCold => TransferType.InternalCold,
                CatiCallTransferType.InternalWarm => TransferType.InternalWarm,
                CatiCallTransferType.ExternalWarm => TransferType.ExternalWarm,
                _ => throw new ArgumentOutOfRangeException(nameof(catiType), $"Unknown transfer type: {catiType}")
            };
        }
        
        private async Task<List<LanguageSpecificSettingsModel>> GetLanguageSpecificSettingsModel(IDispatcher dispatcher, int companyId)
        {
            var ivrLanguageSpecificSettings = await dispatcher.IvrSettingsService.GetAll(companyId);

            var result = new List<LanguageSpecificSettingsModel>();

            foreach (var ivrLanguageSpecificSetting in ivrLanguageSpecificSettings)
            {
                result.Add(new LanguageSpecificSettingsModel()
                {
                    WrongInputAudioUrl = ivrLanguageSpecificSetting.WrongInputAudioUrl,
                    WrongInputExitAudioUrl = ivrLanguageSpecificSetting.WrongInputExitAudioUrl,
                    WrongInputExitText = ivrLanguageSpecificSetting.WrongInputExitText,
                    WrongInputText = ivrLanguageSpecificSetting.WrongInputText,
                    LanguageId = ivrLanguageSpecificSetting.LanguageId
                });
            }

            return result;
        }
        
        private static bool HasIntent(ConsoleState state)
        {
            return state.Intents.Logout || state.Intents.BreakTypeId != null ||
                   state.Intents.SelectTaskChoice;
        }

        private bool HangupNeeded(State operation)
        {
            return operation.SubOperation == null || !(operation.SubOperation.Type == OperationType.Dialing || operation.SubOperation.Type == OperationType.Redialing);
        }

        private static async Task Hangup(ConsoleState state, State operation, IDispatcher dispatcher)
        {
            try
            {
                await dispatcher.ActiveDialService.Hangup(
                    state.Person.CompanyId, state.Person.Id, operation.Survey.CampaignId, 
                    operation.Interview?.InterviewId ?? 0, operation.Call?.Id ?? 0, state.Telephony);
                await dispatcher.RaiseEventAsync(new HangupCompletedEvent());
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new TelephonyErrorEvent(e.Result));
            }
        }
        
        private static async Task ChangeAgentState(IDispatcher dispatcher, ConsoleState state, State operation, bool isAgentReady)
        {
            try
            {
                if (isAgentReady)
                {
                    await dispatcher.TelephonyService.GoReady(state.Person.CompanyId, state.Telephony.Dialer.DialerId,
                        (long)state.Telephony.CampaignId, state.Person.Id);
                    await dispatcher.RaiseEventAsync(new AgentStateEvent(state.Telephony.Dialer.DialerId,
                        (long)state.Telephony.CampaignId, AgentState.READY));
                }
                else
                {
                    string breakName = null;
                    if (state.Intents.BreakTypeId != null)
                    {
                        breakName = state.Settings.BreakTypes.First(x => x.Id == state.Intents.BreakTypeId).Name;
                    }

                    await dispatcher.TelephonyService.GoNotReady(state.Person.CompanyId,
                        state.Telephony.Dialer.DialerId,
                        (long)state.Telephony.CampaignId, state.Person.Id, breakName);
                }

            }
            catch (Exception ex)
            {
                dispatcher.Logger.LogWarning(ex,
                    "Error during changing agent state with SendGoNotReadyImmediately enabled.");
                operation.ChangingAgentStateInProgress = false;
            }
        }
    }
}