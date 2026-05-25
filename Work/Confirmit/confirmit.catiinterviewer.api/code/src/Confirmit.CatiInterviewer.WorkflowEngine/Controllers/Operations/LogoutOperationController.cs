using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using OperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations
{
    public class LogoutOperationController : BaseOperationController<LogoutOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState { }
        public class StartEvent : IEvent { }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public LogoutOperationController() : base(OperationType.Logout) { }

        private static async Task Logout(IDispatcher dispatcher, ConsoleState state)
        {
            // This is special condition for Dynata to support TCPA with Assisted and Cellphone dial types
            if (state.Settings.EnforceManualSelectionForCellPhonePerson || state.Settings.EnableTCPA)
            {
                // Need to return original person's task choice because it was enforced
                await dispatcher.PersonService.SynchronizeTaskChoices(dispatcher.CompanyId, dispatcher.PersonId);
            }
            await dispatcher.PersonService.ClearLoginGroupAsync(state.Person.CompanyId, state.Person.Id);

            await dispatcher.HistoryService.AddLogoutRecord(state.SessionId);

            await dispatcher.RaiseEventAsync(new LogoutEvent());
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("Logout", Logout, state);
                    break;
            }
        }
    }
}
