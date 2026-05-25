using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class InterviewDeliveryWorkflowController : BaseWorkflowController<InterviewDeliveryWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState, IStateWithSurveyInfo, IStateWithInterviewInfo
        {
            public LookupInterviewInfo Data { get; set; }
            SurveyInfo IStateWithSurveyInfo.Survey => Data?.Survey ?? ((Operation as ConsoleWorkflowState)?.Operation as IStateWithSurveyInfo)?.Survey;
            InterviewInfo IStateWithInterviewInfo.Interview => Data?.Interview;
        }

        public class StartEvent : IEvent { }
        public class CanceledEvent : IEvent { }
        public class CompletedEvent : IEvent
        {
            public DeliveredInterviewInfo Data;

            public CompletedEvent(DeliveredInterviewInfo data)
            {
                Data = data;
            }
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public InterviewDeliveryWorkflowController() : base(Common.OperationType.DeliveryInterviewWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    operation.Operation = InterviewLookupWorkflowController.Create().Start(scheduler);
                    break;
                case InterviewLookupWorkflowController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case InterviewLookupWorkflowController.CompletedEvent e:
                    operation.Data = e.Data;
                    if (IsTelephonyNeeded(e.Data))
                    {
                        operation.Operation = SetupTelephonyWorkflowController.Create(e.Data.Survey).Start(scheduler);
                    }
                    else
                    {
                        operation.Operation = InterviewDeliveryOperationController.Create(e.Data).Start(scheduler);
                    }
                    break;
                case SetupTelephonyWorkflowController.CanceledEvent _:
                    scheduler.Schedule("ReleaseCall", ReleaseCall, state, operation);
                    break;
                case SetupTelephonyWorkflowController.CompletedEvent _:
                    if (IsConnectNeeded(operation.Data) && state.Telephony.Dialer != null)
                    {
                        state.Telephony.CallId = operation.Data.Call.Id;
                        operation.Operation = DialOperationController.Create(new DialInfo()
                        {
                            PhoneNumber = operation.Data.Interview.PhoneNumber,
                            Call = operation.Data.Call,
                            Interview = operation.Data.Interview,
                            Survey = operation.Data.Survey
                        }).Start(scheduler);
                    }
                    else
                    {
                        operation.Operation = InterviewDeliveryOperationController.Create(operation.Data).Start(scheduler);
                    }
                    break;
                case DialOperationController.CompletedEvent e:
                    if (e.CallOutcome == CallOutcome.Connected)
                    {
                        operation.Data.CallOutcome = CallOutcome.Connected;
                        operation.Operation = InterviewDeliveryOperationController.Create(operation.Data).Start(scheduler);
                    }
                    else
                    {
                        operation.Operation = CompleteInterviewOperationController.Create(new CompleteInterviewData()
                        {
                            OperationType = CompleteInterviewOperationType.NotConnectedCall,
                            Survey = operation.Data.Survey,
                            Call = operation.Data.Call,
                            Interview = operation.Data.Interview,
                            Appointment = null,
                            InterviewStartTime = scheduler.GetUtcNow(),
                            Its = InterviewStatus.FromCallOutcome(e.CallOutcome).Code,
                            LinkedInterviewSessionId = null
                        }).Start(scheduler);
                    }
                    break;
                case InterviewDeliveryOperationController.CompletedEvent e:
                    scheduler.Schedule(new CompletedEvent(e.Data));
                    break;
                case CompleteInterviewOperationController.CompletedEvent _:
                    operation.Data = null;
                    if (state.Intents.HasActive())
                    {
                        scheduler.Schedule(new CanceledEvent());
                    }
                    else
                    {
                        operation.Operation = InterviewLookupWorkflowController.Create().Start(scheduler);
                    }
                    break;
                case DialOperationController.FailedEvent e:
                    operation.Operation = ErrorOperationController.Create(Incidents.WorkingWithTelephony, MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId)).Start(scheduler);
                    break;
                case CompleteInterviewOperationController.FailedEvent e:
                    operation.Operation = ErrorOperationController.Create(Incidents.CompleteNotConnectedInterview, MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId)).Start(scheduler);
                    break;
            }
        }

        private bool IsTelephonyNeeded(LookupInterviewInfo data)
        {
            if (GetDialingMode(data) != DialingMode.Manual)
                return true;

            if (data.ActiveDial != null)
                return true;

            return false;
        }

        private bool IsConnectNeeded(LookupInterviewInfo data)
        {
            return GetDialingMode(data) == DialingMode.Automatic || IsIncomingTransfer(data);
        }

        public bool IsIncomingTransfer(LookupInterviewInfo data)
        {
            return data.ActiveDial?.TransferId != null;
        }
        
        private static DialingMode GetDialingMode(LookupInterviewInfo data)
        {
            return DialingModeService.GetDialingMode(data.Survey, data.Interview, data.Call.DialType);
        }

        public static async Task ReleaseCall(IDispatcher dispatcher, ConsoleState state, State operation)
        {
            await dispatcher.InterviewService.ReleaseCall(state.Person.CompanyId, operation.Data.Interview.SurveyId,
                operation.Data.Interview.InterviewId);

            await dispatcher.RaiseEventAsync(new CanceledEvent());
        }
    }
}
