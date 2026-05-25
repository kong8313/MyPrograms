using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations
{
    public class ConfirmOperationController : BaseOperationController<ConfirmOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public string Incident { get; set; }
            public Message Message { get; set; }
            public ConfirmOption[] Options { get; set; }
        }

        public class StartEvent : IEvent
        {
            public string Incident { get; }
            public Message Message { get; }
            public ConfirmOption[] Options { get; }

            public StartEvent(string incident, Message message, ConfirmOption[] options)
            {
                Incident = incident;
                Message = message;
                Options = options;
            }
        }

        public class CompletedEvent : IEvent
        {
            public CompletedEvent(ConfirmOption option)
            {
                Option = option;
            }

            public ConfirmOption Option { get; set; }
        }


        public static OperationStarter<State> Create(string incident, Message message, params ConfirmOption[] options)
        {
            return new OperationStarter<State>(new StartEvent(incident, message, options));
        }

        public ConfirmOperationController() : base(OperationType.Confirm)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Incident = e.Incident;
                    operation.Message = e.Message;
                    operation.Options = e.Options;
                    break;
                case ConfirmEvent e:
                    scheduler.Schedule(new CompletedEvent(e.Option));
                    break;
            }
        }
    }
}
