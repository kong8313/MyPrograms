using System;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class ResultOperationController : BaseOperationController<ResultOperationController.State>
    {
        public class StartEvent : IEvent
        {
            public ISerializableOperationResultEvent Result { get; }

            public StartEvent(ISerializableOperationResultEvent result)
            {
                Result = result;
            }
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public ISerializableOperationResultEvent Result { get; set; }
        }


        public class CompletedEvent : IEvent { }

        public ResultOperationController() : base(WorkflowEngine.Common.OperationType.ConfirmOperationResult) { }

        public static OperationStarter<State> Create(ISerializableOperationResultEvent result)
        {
            return new OperationStarter<State>(new StartEvent(result));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    if (state.Person.IsIvrAgent())
                    {
                        scheduler.Schedule(new CompletedEvent());
                    }
                    else
                    {
                        operation.Result = e.Result;
                    }
                    
                    break;
                case ConfirmSubOperationEvent _:
                    scheduler.Schedule(new CompletedEvent());
                    break;
            }
        }
    }
}