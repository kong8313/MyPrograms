using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations
{
    public class ErrorOperationController : BaseOperationController<ErrorOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public string Incident { get; set; }
            public Message Message { get; set; }
        }

        public ErrorOperationController() : base(OperationType.Error)
        {
        }

        public class StartEvent : IEvent
        {
            public string Incident { get; set; }
            public Message Message { get; set; }

            public StartEvent(string incident, Message message)
            {
                Incident = incident;
                Message = message;
            }
        }

        public static OperationStarter<State> Create(string incident, Message message)
        {
            return new OperationStarter<State>(new StartEvent(incident, message));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Incident = e.Incident;
                    operation.Message = e.Message;
                    break;
            }
        }
    }
}
