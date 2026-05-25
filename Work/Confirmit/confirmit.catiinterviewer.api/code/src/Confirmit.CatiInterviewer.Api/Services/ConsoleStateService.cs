using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common.Exceptions;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureDialType;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Ivr;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.CatiInterviewer.WorkflowEngine.State.Serializer;
using JsonSerializer = System.Text.Json.JsonSerializer;
using OperationStatus = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationStatus;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class ConsoleStateService
    {
        private const int BackendErrorId = 300;

        public DbTask ConvertToTask(ConsoleState state)
        {
            if (state == null)
                return null;

            var task = new DbTask()
            {
                IsWebConsole = true,
                PersonSID = state.Person.Id,
                StartSessionTime = state.Times.StartSessionTime,
                SessionId = state.SessionId ?? 0,
                JsonContext = JsonSerializer.Serialize(GetTaskContext(state)),
                JsonWebConsoleState = ConsoleStateSerializer.Serialize(state),
                //Actually we have to set StartTime to avoid problem with TaskTerminate. CATI Backend.TaskService.AddHistoryRecordIfNeeded method contains logic to write 
                //history records only if Task.StartTime  is not null. The StartTime is updated in following cases:
                // * On login: startTime = now
                // * On wrapup(complete interview): startTime = now
                // * On take break: startTime = null
                // * On complete break: startTime = now
                // * On ConsoleService.StartInterview : startTime = now, if was null.
                // Looks like that means a time when interviewer started to wait a next/current interview
                StartTime = state.Times.LastInterviewCompleteTime ?? state.Times.StartSessionTime,
                ProblemId = state.Message != null && state.Message.Severity == Severity.Error
                    ? BackendErrorId
                    : (int)state.Telephony.Error,
                StationId = state.Telephony.StationId,
                SurveySID = ConsoleStateReader.GetSurvey(state)?.Id ?? state.ActiveCall?.SurveyId ?? 0,
                CallID = state.ActiveCall?.Id ?? 0,
                InterviewID = state.ActiveCall?.InterviewId ?? 0,
                State = state.Task.CurrentQuestion,
                LastKeepAliveTime = state.ConnectionState.LastDisconnectedTime,
                DialTypeId = (byte)state.Person.DialType,
                DialerId = ConsoleStateReader.GetDialerId(state),
                IsDialerAgentLocal = state.Telephony.Dialer?.IsLocalExtensionNumber ?? false,
                StationExtensionNumber = state.Telephony.Dialer?.ExtensionNumber ?? "",
                IsLoginRCToDialer = !state.Telephony.IsPredictive,
                DiallingMode = (int?)ConsoleStateReader.GetDialingMode(state) ?? 0,
                LinkedCallId = state.Task.LinkedCallId,
                LinkedChain = state.Task.LinkedChain == null || !state.Task.LinkedChain.Any() ? null : JsonSerializer.Serialize(state.Task.LinkedChain),
                LinkedInterviewSessionId = state.Task.LinkedInterviewSessionId,
                CallType = (byte)(state.ActiveCall?.Type ?? 0),
                CallCenterID = state.Person.CallCenterId
            };

            switch (state.ActiveOperation())
            {
                case InterviewingOperationController.State operation:
                    if (operation.Reviewing)
                    {
                        task.InterviewState = (byte)InterviewState.OPENEND_REVIEW;
                        task.OpenEndReviewStartTime = state.Times.LastOpenendReviewStartTime;
                    }
                    else
                    {
                        switch (operation.SubOperation)
                        {
                            case DialOperationController.State _:
                                task.InterviewState = (byte)InterviewState.DIALLING;
                                break;
                            case RedialOperationController.State _:
                                task.InterviewState = (byte)InterviewState.REDIALLING;
                                break;
                            case OutgoingTransferOperationController.State _:
                                task.InterviewState = (byte)InterviewState.OUTGOING_TRANSFER;
                                break;
                            case IncomingTransferOperationController.State _:
                                task.InterviewState = (byte)InterviewState.INCOMING_TRANSFER;
                                break;
                            default:
                                task.InterviewState = (byte)InterviewState.INTERVIEWING;
                                break;
                        }
                    }

                    task.TzID = operation.Interview.TimezoneId;
                    task.TimeCallDelivered = state.Times.LastInterviewDeliveryTime;

                    task.CallConnectionState = (byte)ConvertConnectionStateToDto(operation.TelephoneConnection);
                    break;
                case CompleteInterviewOperationController.State _:
                    task.InterviewState = (byte)InterviewState.INTERVIEW_WRAP_UP;
                    break;
                case DialOperationController.State operation:
                    task.InterviewState = (byte)InterviewState.DIALLING;
                    task.TimeStateChanged = operation.OperationStartTime;
                    break;
                case NoCallsOperationController.State _:
                    task.InterviewState = (int)InterviewState.NO_CALLS;
                    task.TimeStateChanged = state.ActiveOperation<InterviewLookupWorkflowController.State>().OperationStartTime;
                    //task.TimeStateChanged = operation.OperationStartTime;
                    task.State = null;
                    break;
                case BreakOperationController.State operation:
                    task.BreakTypeId = operation.BreakType.Id;
                    task.InterviewState = (int)InterviewState.WAITING;
                    task.TimeStateChanged = operation.OperationStartTime;
                    task.State = null;
                    break;
                case { } operation and
                        (SelectingSurveyOperationController.State or
                        SelectingInterviewOperationController.State or
                        SelectingTaskChoiceOperationController.State or
                        SelectingDialTypeOperationController.State or 
                        IvrWaitingScheduleOperationController.State):
                    task.InterviewState = (int)InterviewState.SELECTING;
                    task.TimeStateChanged = operation.OperationStartTime;
                    task.State = null;
                    break;
                case PredictiveLookupInterviewOperationController.State operation:
                    task.TimeStateChanged = operation.OperationStartTime;
                    task.InterviewState = (int)InterviewState.WAITING;
                    task.State = null;
                    break;
                default:
                    task.InterviewState = (int)InterviewState.WAITING;
                    task.State = null;
                    break;
            }

            switch (state.ActiveOperation())
            {
                case LoginOperationController.State _:
                    task.StatusLogout = (int)LoginState.LOGGING_IN;
                    break;
                case LogoutOperationController.State _:
                    task.StatusLogout = (int)LoginState.LOGGING_OUT;
                    break;
                case BreakOperationController.State _:
                    task.StatusLogout = (int)LoginState.BREAK;
                    break;
                default:
                    task.StatusLogout = (int)LoginState.LOGGED_IN;
                    break;
            }

            switch (state.ActiveOperation())
            {
                case LoginToDialerOperationController.State _:
                    task.LoggedInToDialerState = (int)LoginState.LOGGING_IN;
                    break;
                case LogoutFromDialerOperationController.State _:
                    task.LoggedInToDialerState = (int)LoginState.LOGGING_OUT;
                    break;
                default:
                    task.LoggedInToDialerState = state.Telephony.Dialer == null ? (byte)LoginState.NOT_LOGGED_IN : (byte)LoginState.LOGGED_IN;
                    break;
            }

            return task;
        }

        public ConsoleState ConvertFromTask(DbTask task)
        {
            if (task == null)
                return null;

            if (!task.IsWebConsole)
                throw new DesktopConsoleConflictException();

            var result = ConsoleStateSerializer.Deserialize(task.JsonWebConsoleState);

            result.Task.CurrentQuestion = task.State;
            result.Task.LinkedCallId = task.LinkedCallId;
            result.Task.LinkedChain = string.IsNullOrEmpty(task.LinkedChain) ? null : JsonSerializer.Deserialize<List<LinkedChainItem>>(task.LinkedChain);
            result.Task.LinkedInterviewSessionId = task.LinkedInterviewSessionId;
            SetTaskContext(result, JsonSerializer.Deserialize<DbTaskContext>(task.JsonContext));

            return result;
        }

        public ConsoleData ConvertToDto(ConsoleState state)
        {
            if (state == null) return null;

            return new ConsoleData()
            {
                Domain = state.Domain,
                Person = ConvertToDto(state.Person),
                Operation = ConvertOperationToDto(state),
                Intents = ConvertIntentsToDto(state.Intents),
                Commands = ConvertToDtoCommands(state),
                Telephony = ConvertTelephonyToDto(state.Telephony),
                Preferences = ConvertPreferencesToDto(state.Preferences),
                Monitoring = ConvertToDtoMonitoring(state.Monitoring),
                Timestamp = DateTime.UtcNow,
                Message = ConvertToDto(state.Message),
                SupervisorMessage = ConvertToDto(state.SupervisorMessage),
                Settings = ConvertToDtoSettings(state.Settings),
                ETag = state.ETag,
                IsTerminateActive = state.IsTerminateActive,
                UnreadMessageCount = state.UnreadMessageCount,
                SoftphoneClient = ConvertToDtoSoftphoneClient(state.SoftphoneClient),
            };
        }

        private SoftphoneClientData ConvertToDtoSoftphoneClient(SoftphoneClient softphoneClient)
        {
            if (softphoneClient == null) return null;

            return new SoftphoneClientData
            {
                Login = softphoneClient.Login,
                Password = softphoneClient.Password,
                FrontendUrl = softphoneClient.FrontendUrl,
                Host = softphoneClient.Host
            };
        }

        private SupervisorMessageData ConvertToDto(SupervisorMessage supervisorMessage)
        {
            if (supervisorMessage == null) return null;

            return new SupervisorMessageData
            {
                Id = supervisorMessage.Id.ToString(),
                SupervisorName = supervisorMessage.SupervisorName,
                Message = supervisorMessage.Message,
            };
        }

        private SettingsData ConvertToDtoSettings(Settings settings)
        {
            if (settings == null) return null;

            return new SettingsData()
            {
                ShowRedialButton = settings.ShowRedialButton,
                ShowInternalCallTransferButton = settings.EnableInternalTransfer && settings.EnableCallTransfer,
                ShowExternalCallTransferButton = settings.EnableExternalTransfer && settings.EnableCallTransfer,
                EnablePreviousPageToolbarButton = settings.EnablePreviousPageToolbarButton,
                EnableNextPageToolbarButton = settings.EnableNextPageToolbarButton,
                EnableAppointmentToolbarButton = settings.EnableAppointmentToolbarButton,
                EnableRedoToolbarButton = settings.EnableRedoToolbarButton,
                EnableFastForwardToolbarButton = settings.EnableFastForwardToolbarButton,
                EnableRedialToolbarButton = settings.EnableRedialToolbarButton,
                EnableInternalCallTransferButton = settings.EnableInternalCallTransferButton,
                EnableExternalCallTransferButton = settings.EnableExternalCallTransferButton,
                EnableHangUpToolbarButton = settings.EnableHangUpToolbarButton,
                EnableLogoutAfterFinishToolbarButton = settings.EnableLogoutAfterFinishToolbarButton,
                EnableTerminateToolbarButton = settings.EnableTerminateToolbarButton,
                EnableTakeBreakToolbarButton = settings.EnableTakeBreakToolbarButton,
                EnableChangeTaskChoiceToolbarButton = settings.EnableChangeTaskChoiceToolbarButton,
                EnableAppointmentsListToolbarButton = settings.EnableAppointmentsListToolbarButton,
                EnableRefreshToolbarButton = settings.EnableRefreshToolbarButton,
                EnableLogoutToolbarButton = settings.EnableLogoutToolbarButton,
                EnableRedialNewNumberRedialDialogAbility = settings.EnableRedialNewNumberRedialDialogAbility,
                EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes = settings.EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes,
                EnableAbilityToCancelDial = settings.EnableAbilityToCancelDial,
                EnableLogoutFromErrorAndWaitingScreen = settings.EnableLogoutFromErrorAndWaitingScreen,
                EnableScriptErrorsLogging = settings.EnableScriptErrorsLogging,
                EnableMessaging = settings.EnableMessaging,
                EnableTwoWayMessaging = settings.EnableTwoWayMessaging,
                EnableSoftphoneIntegration = settings.EnableSoftphoneIntegration,
                BreakTypes = settings.BreakTypes.Select(ConvertToDtoBreakType).ToList(),
                GoodConnectionThresholdMs = settings.GoodConnectionThresholdMs,
                NormalConnectionThresholdMs = settings.NormalConnectionThresholdMs,
                EnableAppointmentTimeZoneAdjustment = settings.EnableAppointmentTimeZoneAdjustment,
                EnableAutomaticScrolling = settings.EnableAutomaticScrolling,
                EnforceCatiHostNameForSurveys = settings.EnforceCatiHostNameForSurveys,
                ManualDialTypeSelection = settings.ManualDialTypeSelection,
                ShowPerformanceMetrics = settings.ShowPerfomanceMetrics,
                EnableAgentAssistedDialling = settings.EnableAgentAssistedDialling,
                EnableTCPA = settings.EnableTCPA,
            };
        }

        private static DbTaskContext GetTaskContext(ConsoleState state)
        {
            return new DbTaskContext() {
                DialHistories = new List<TaskDialHistory>(state.Telephony.DialHistories.Select(x =>
                    new TaskDialHistory {
                        DialId = x.DialId,
                        StartTime = x.StartTime,
                        FinishTime = x.FinishTime,
                        DialerCallerId = x.DialerCallerId,
                        TelephoneNumber = x.TelephoneNumber,
                        RingTime = x.RingTime,
                        CallOutcomeMetadata = x.CallOutcomeMetadata,
                        DialerCallOutcome = x.DialerCallOutcome
                    })),
                TransferOptions = state.Telephony.ActiveDial?.TransferOptions,
                ActiveDialId = state.Telephony.ActiveDial?.Id,
                TransferId = state.Telephony.ActiveDial?.TransferId,
                ActiveDialStart = state.Telephony.ActiveDial?.ActiveDialStart,
                ActiveDialDialerCallerId = state.Telephony.ActiveDial?.DialerCallerId,
                ActiveDialTelephoneNumber = state.Telephony.ActiveDial?.TelephoneNumber,
                ActiveDialRingTime = state.Telephony.ActiveDial?.RingTime,
                ActiveDialCallOutcomeMetadata = state.Telephony.ActiveDial?.CallOutcomeMetadata,
                ActiveDialCallOutcome = state.Telephony.ActiveDial?.DialerCallOutcome,
                IsLiveMonitoringEnabled = state.Monitoring.Enabled
            };
        }

        private static void SetTaskContext(ConsoleState state, DbTaskContext context)
        {
            //Actually it is short fix to avoid problem with duplicates when we insert records into BvDialHistoryToInterviewHistory because it
            state.Telephony.DialHistories = new List<DialHistory>(context.DialHistories.GroupBy(x => x.DialId).Select(x =>
                new DialHistory {
                    DialId = x.Key,
                    StartTime = x.Min(d => d.StartTime),
                    FinishTime = x.Max(d => d.FinishTime),
                    DialerCallerId = x.FirstOrDefault(d => d.DialerCallerId != null)?.DialerCallerId,
                    TelephoneNumber = x.FirstOrDefault(d => d.TelephoneNumber != null)?.TelephoneNumber,
                    RingTime = x.FirstOrDefault(d => d.RingTime != 0)?.RingTime ?? 0,
                    CallOutcomeMetadata = x.FirstOrDefault(d => d.CallOutcomeMetadata != null)?.CallOutcomeMetadata,
                    DialerCallOutcome = x.FirstOrDefault(d => d.DialerCallOutcome != null)?.DialerCallOutcome
                }));

            state.Telephony.ActiveDial = context.ActiveDialId != null ? new TaskContext()
            {
                Id = (long)context.ActiveDialId,
                TransferId = context.TransferId,
                ActiveDialStart = (DateTime)context.ActiveDialStart,
                TransferOptions = context.TransferOptions,
                DialerCallerId = context.ActiveDialDialerCallerId,
                TelephoneNumber = context.ActiveDialTelephoneNumber,
                RingTime = context.ActiveDialRingTime,
                CallOutcomeMetadata = context.ActiveDialCallOutcomeMetadata,
                DialerCallOutcome = context.ActiveDialCallOutcome
            } : null;

            state.Monitoring.Enabled = context.IsLiveMonitoringEnabled;
        }

        private static PersonData ConvertToDto(PersonInfo person)
        {
            if (person == null) return null;

            return new PersonData()
            {
                CompanyId = person.CompanyId,
                PersonId = person.Id,
                Name = person.Name,
                TaskChoice = person.TaskChoice,
                DialType = person.DialType,
                TaskChoicePermissions = person.TaskChoicePermissions.GetFlags().Select(x => x.GetFirstAllowed()).ToArray()
            };
        }

        private OperationData ConvertOperationToDto(ConsoleState consoleState)
        {
            var operation = consoleState.ActiveOperation();
            if (operation == null) return null;

            switch (operation)
            {
                case InterviewingOperationController.State state:
                    return new InterviewingOperationData()
                    {
                        Type = OperationType.Interviewing,
                        ProjectId = state.Survey?.ProjectId,
                        InterviewId = state.Interview?.InterviewId ?? 0,
                        InterviewUrl = state.InterviewUrl,
                        InterviewLanguage = state.Language?.Id ?? 0,
                        StartTime = consoleState.Times.LastInterviewDeliveryTime ?? DateTime.UtcNow,
                        SurveyName = state.Survey?.Name,
                        RespondentTimezoneId = state.RespondentTimezoneInfo?.Id ?? 0,
                        TimezoneDifferenceInMinutes = Convert.ToInt32(state.RespondentTimezoneInfo?.Bias.TotalMinutes),
                        RespondentTimezoneName = state.RespondentTimezoneInfo?.Name,
                        SurveyLanguages = state.SurveyLanguages,
                        Recording = ConvertRecordingToDto(state.Recording),
                        Reviewing = state.Reviewing,
                        CallType = state.CallType,
                        InternalTransferType = state.Survey?.InternalTransferType,
                        ExternalTransferType = state.Survey?.ExternalTransferType,
                        Appointment = ConvertToDtoAppointment(state),
                        Operation = ConvertSubOperationToDto(state.SubOperation),
                        TelephoneConnection = state.TelephoneConnection,
                        IsLinkedInterview = state.IsLinkedInterview,
                        CurrentSoundFile = state.CurrentSoundFile
                    };
                case NoCallsOperationController.State e when !e.InLoadingState:
                    return new NoCallsOperationData
                    {
                        Type = OperationType.NoCalls,
                        ReasonCode = e.ReasonCode,
                        OperationStartTime = operation.OperationStartTime
                    };
                case BreakOperationController.State state:
                    return new BreakOperationData
                    {
                        Type = OperationType.Break,
                        BreakType = ConvertToDtoBreakType(state.BreakType),
                        StartTime = state.StartTime
                    };
                case EditTelephonyConfigurationOperationController.State state:
                    return new ConfiguringTelephonyOperationData
                    {
                        Type = OperationType.ConfiguringTelephony,
                        ExtensionNumber = state.Configuration.ExtensionNumber,
                        IsExtensionNumberEditable = state.Configuration.IsDynamicExtensionNumberAllowed,
                        StationId = consoleState.Telephony.StationId
                    };
                case ConfirmOperationController.State state:
                    return new ConfirmOperationData()
                    {
                        Type = OperationType.Confirm,
                        Incident = state.Incident,
                        Message = ConvertToDto(state.Message),
                        Options = state.Options
                    };
                case ErrorOperationController.State state:
                    return new ErrorOperationData()
                    {
                        Type = OperationType.Error,
                        Incident = state.Incident,
                        Message = ConvertToDto(state.Message),
                    };
                case SelectingTaskChoiceOperationController.State state:
                    return new SimpleOperationData()
                    {
                        Type = state.IsFinishing ? OperationType.Waiting : OperationType.SelectingTaskChoice,
                        OperationStartTime = operation.OperationStartTime
                    };
                case SelectingDialTypeOperationController.State _:
                    return new SimpleOperationData()
                    {
                        Type = OperationType.SelectingDialType,
                        OperationStartTime = operation.OperationStartTime
                    };
                case SelectingSurveyOperationController.State state when !state.InProcess:
                    return new SimpleOperationData
                    {
                        Type = OperationType.SelectingSurvey,
                    };
                case SelectingInterviewOperationController.State state when !state.InProcess:
                    return new SimpleOperationData
                    {
                        Type = OperationType.SelectingInterview,
                    };
                case LoginSoftphoneAgentOperationController.State _:
                    return new SimpleOperationData
                    {
                        Type = OperationType.LoginToSoftphone,
                        OperationStartTime = operation.OperationStartTime,
                        InternalType = operation.Type
                    };
                default:
                    return new SimpleOperationData
                    {
                        Type = OperationType.Waiting,
                        OperationStartTime = operation.OperationStartTime,
                        InternalType = operation.Type
                    };
            }
        }

        private SubOperationData ConvertSubOperationToDto(ConsoleOperationState subOperation)
        {
            if (subOperation == null) return null;

            switch (subOperation)
            {
                case DialOperationController.State state:
                    return new DialOperationData
                    {
                        Type = OperationType.Dialing,
                        Status = OperationStatus.Running,
                        PhoneNumber = state.DialInfo.PhoneNumber,
                        DialingText = state.DialInfo.DialingText
                    };
                case RedialOperationController.State state:
                    return new RedialOperationData
                    {
                        Type = OperationType.Redialing,
                        Status = OperationStatus.Running,
                        PhoneNumber = state.DialInfo.PhoneNumber,
                    };
                case OutgoingTransferOperationController.State state:
                    var data = new OutgoingTransferOperationData
                    {
                        Type = OperationType.Transfering,
                        Status = OperationStatus.Running,
                        Initialized = state.Initialized,
                        Options = state.Options,
                        ConnectionState = state.ConnectionState,
                        Initiator = state.Initiator,
                        Respondent = state.Respondent
                    };

                    if (state.Target != null )
                    {
                        data.Target = new TransferParticipant
                        {
                            ParticipantType = state.Target.ParticipantType,
                            Resource = state.IsResourceHidden ? state.ResourceDescription : state.Target.Resource,
                            DialingState = state.Target.DialingState,
                            DialingStateOutcome = state.Target.DialingStateOutcome
                        };
                    }

                    return data;
                case IncomingTransferOperationController.State state:
                    return new IncomingTransferOperationData
                    {
                        Type = OperationType.IncomingTransfer,
                        Status = OperationStatus.Running,
                        Initialized = state.Initialized,
                        ConnectionState = state.ConnectionState,
                        Initiator = state.Initiator,
                        Respondent = state.Respondent,
                        Target = state.Target
                    };

                case ResultOperationController.State state:
                    switch (state.Result)
                    {
                        case DialOperationController.CompletedEvent evt:
                            return new DialCompletedOperationData()
                            {
                                Type = OperationType.Dialing,
                                Status = OperationStatus.Completed,
                                Outcome = (int)evt.CallOutcome,
                                OutcomeName = evt.CallOutcome.ToString(),
                                PhoneNumber = evt.PhoneNumber
                            };
                        case DialOperationController.FailedEvent evt:
                            return new DialFailedOperationData()
                            {
                                Type = OperationType.Dialing,
                                Status = OperationStatus.Failed,
                                ErrorCode = (int)evt.TelephonyError,
                                ErrorName = evt.TelephonyError.ToString()
                            };
                        case RedialOperationController.CompletedEvent evt:
                            return new RedialCompletedOperationData()
                            {
                                Type = OperationType.Redialing,
                                Status = OperationStatus.Completed,
                                Outcome = (int)evt.CallOutcome,
                                OutcomeName = evt.CallOutcome.ToString(),
                                PhoneNumber = evt.PhoneNumber
                            };
                        case RedialOperationController.FailedEvent evt:
                            return new RedialFailedOperationData()
                            {
                                Type = OperationType.Redialing,
                                Status = OperationStatus.Failed,
                                ErrorCode = (int)evt.TelephonyError,
                                ErrorName = evt.TelephonyError.ToString()
                            };
                        case OutgoingTransferOperationController.CanceledEvent evt:
                            return new OutgoingTransferCompletedOperationData()
                            {
                                Type = OperationType.Transfering,
                                Status = OperationStatus.Canceled,
                                Options = evt.Options,
                            };
                        case OutgoingTransferOperationController.CompletedEvent evt:
                            return new OutgoingTransferCompletedOperationData()
                            {
                                Type = OperationType.Transfering,
                                Status = OperationStatus.Completed,
                                Options = evt.Options,
                            };
                        case OutgoingTransferOperationController.FailedEvent evt:
                            return new OutgoingTransferCompletedOperationData()
                            {
                                Type = OperationType.Transfering,
                                Status = OperationStatus.Failed,
                                Options = evt.Options,
                            };
                        case IncomingTransferOperationController.CompletedEvent evt:
                            return new IncomingTransferCompletedOperationData()
                            {
                                Type = OperationType.IncomingTransfer,
                                Status = OperationStatus.Completed,
                                ConnectionState = evt.ConnectionState,
                                Initiator = evt.Initiator,
                                Respondent = evt.Respondent,
                                Target = evt.Target
                            };
                        default:
                            throw new ArgumentOutOfRangeException();

                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(subOperation));
            }
        }

        private TelephonyData ConvertTelephonyToDto(ConsoleTelephonyState state)
        {
            return new TelephonyData
            {
                IsDialerAvailable = state.Dialer != null || state.DisabledByInterviewer,
                LoggedInToDialer = state.Dialer != null,
                IsPauseOrResumePlaybackSupported = state.Dialer?.IsPauseOrResumePlaybackSupported ?? false
            };
        }

        private AppointmentData ConvertToDtoAppointment(InterviewingOperationController.State state)
        {
            return state.Appointment == null ? null : new AppointmentData()
            {
                Id = state.Appointment.Id,
                ProjectId = state.Appointment.ProjectId,
                AppointmentDateTime = state.Appointment.AppointmentDateTime,
                ExpirationDateTime = state.Appointment.ExpirationDateTime,
                InterviewId = state.Appointment.InterviewId,
                OutsideShift = state.Appointment.OutsideShift,
                TimeZoneId = state.Appointment.TimeZoneId,
                TimezoneDisplayName = state.Appointment.TimezoneDisplayName,
                TimezoneDifference = state.Appointment.TimezoneDifference
            };
        }

        private static RecordingData ConvertRecordingToDto(RecordingController.State recording)
        {
            return new RecordingData()
            {
                Started = recording.Started,
                Id = recording.Id
            };
        }

        private static IntentsData ConvertIntentsToDto(ConsoleIntentsState intents)
        {
            if (intents == null) return null;

            return new IntentsData
            {
                BreakTypeId = intents.BreakTypeId,
                Logout = intents.Logout,
                SelectTaskChoice = intents.SelectTaskChoice
            };
        }

        private static PreferencesData ConvertPreferencesToDto(ConsolePreferencesState preferences)
        {
            if (preferences == null)
            {
                return null;
            }
            return new PreferencesData()
            {
                SelectedTaskChoiceMode = preferences.SelectedTaskChoiceMode.ToString()
            };
        }

        private static MonitoringData ConvertToDtoMonitoring(ConsoleMonitoringState monitoring)
        {
            return new MonitoringData()
            {
                Started = monitoring.Started,
                Id = monitoring.SessionId?.ToString()
            };

        }

        private static List<CommandData> ConvertToDtoCommands(ConsoleState state)
        {
            return (from commandController in CommandControllerProvider.Controllers
                    where commandController.CanExecute(state)
                    select new CommandData
                    {
                        Name = commandController.Type,
                        ETag = commandController.GetEtag(state)
                    })
                .ToList();
        }

        private static BreakTypeData ConvertToDtoBreakType(BreakType breakType)
        {
            if (breakType == null) return null;

            return new BreakTypeData
            {
                Id = breakType.Id,
                Name = breakType.Name,
                IsPaid = breakType.IsPaid,
                YellowThresholdInSec = breakType.YellowThreshold,
                RedThresholdInSec = breakType.RedThreshold
            };
        }

        private MessageData ConvertToDto(Message message)
        {
            if (message == null) return null;

            return new MessageData
            {
                Severity = message.Severity,
                Message = message.MessageCode,
                Parameters = message.Parameters
            };
        }

        private static CallConnectionState ConvertConnectionStateToDto(DialConnectionState connectionState)
        {
            return connectionState switch
            {
                DialConnectionState.NotConnectedYet => CallConnectionState.NotDialed,
                DialConnectionState.Connecting => CallConnectionState.NotDialed,
                DialConnectionState.Connected => CallConnectionState.Connected,
                DialConnectionState.Disconnected => CallConnectionState.Disconnected,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
