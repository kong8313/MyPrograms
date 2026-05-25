using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class EditTelephonyConfigurationOperationController : BaseOperationController<EditTelephonyConfigurationOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public DialerConfiguration Configuration { get; set; }
        }
        
        public class StartEvent : IEvent 
        {
            public DialerConfiguration Configuration { get; }

            public StartEvent(DialerConfiguration configuration)
            {
                Configuration = configuration;
            }
        }

        public class CanceledEvent : IEvent { }

        public class CompletedEvent : IEvent
        {
            public bool Disabled { get; }
            public DialerConfiguration Configuration { get; }

            public CompletedEvent(bool disabled, DialerConfiguration configuration)
            {
                Disabled = disabled;
                Configuration = configuration;
            }
        }

        public static OperationStarter<State> Create(DialerConfiguration configuration)
        {
            return new OperationStarter<State>(new StartEvent(configuration));
        }

        public EditTelephonyConfigurationOperationController() : base(OperationType.EditTelephonyConfiguration)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Configuration = e.Configuration;
                    break;
                case IOperationCancelingIntentEvent e when e.Active:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case ConfigureTelephonyEvent e:
                    if(operation.Configuration.IsDynamicExtensionNumberAllowed)
                    {
                        operation.Configuration.ExtensionNumber = e.ExtensionNumber;
                    }
                    scheduler.Schedule(new CompletedEvent(e.Disable, e.Disable ? null : operation.Configuration));
                    break;

            }
        }
    }
}
