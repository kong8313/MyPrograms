using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class InterviewingWorkflowController : BaseWorkflowController<InterviewingWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState { }

        public class StartEvent : IEvent
        {
            public DeliveredInterviewInfo Data;

            public StartEvent(DeliveredInterviewInfo data)
            {
                Data = data;
            }
        }

        public class CompletedEvent : IEvent
        {
            public CompleteInterviewData Data { get; set; }

            internal CompletedEvent(CompleteInterviewData data)
            {
                Data = data;
            }
        }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public FailedEvent(DialerConfiguration configuration, DialerErrorCode telephonyError)
            {
                Configuration = configuration;
                TelephonyError = telephonyError;
            }

            public DialerConfiguration Configuration { get; }
            public DialerErrorCode TelephonyError { get; }
        }

        public static OperationStarter<State> Create(DeliveredInterviewInfo data)
        {
            return new OperationStarter<State>(new StartEvent(data));
        }

        public InterviewingWorkflowController() : base(Common.OperationType.InterviewingWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    state.Telephony.CallId = e.Data.Call.Id;
                    operation.Operation = InterviewingOperationController.Create(e.Data).Start(scheduler);
                    break;
                case InterviewingOperationController.CompletedEvent e:
                    operation.Operation = CompleteInterviewOperationController.Create(e.CompleteInterviewData).Start(scheduler);
                    break;
                case InterviewingOperationController.FailedEvent e:
                    scheduler.Schedule(new FailedEvent(state.Telephony.Dialer, e.TelephonyError));
                    break;
                case CompleteInterviewOperationController.CompletedEvent e:
                    if (state.Task.LinkedCallId != null)
                    {
                        operation.Operation = StartLinkedInterviewOperationController.Create(e.Data).Start(scheduler);
                        state.Task.LinkedInterviewSessionId = e.Data.LinkedInterviewSessionId;
                    }
                    else
                    {
                        state.Telephony.CallId = null;
                        state.Task.LinkedInterviewSessionId = null;
                        state.Task.LinkedChain = null;
                        scheduler.Schedule(new CompletedEvent(e.Data));
                    }
                    break;
                case CompleteInterviewOperationController.FailedEvent e:
                    state.Telephony.CallId = null;
                    scheduler.Schedule(new FailedEvent(state.Telephony.Dialer, e.TelephonyError));
                    break;
                case StartLinkedInterviewOperationController.CompletedEvent e:
                    state.Telephony.CallId = e.Data.Call.Id;
                    state.Task.LinkedChain = e.LinkedChain;
                    state.Task.LinkedCallId = null;
                    operation.Operation = InterviewingOperationController.Create(e.Data).Start(scheduler);
                    break;
                case StartLinkedInterviewOperationController.FailedEvent e:
                    state.Telephony.CallId = null;
                    state.Message = e.Message;
                    break;
            }
        }
    }
}
