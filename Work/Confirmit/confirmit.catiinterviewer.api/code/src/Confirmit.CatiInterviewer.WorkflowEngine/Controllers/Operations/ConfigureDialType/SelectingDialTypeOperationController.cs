using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureDialType;

public class SelectingDialTypeOperationController : BaseOperationController<SelectingDialTypeOperationController.State>
{
    /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState 
        { 
            public bool IsFinishing { get; set; }
        }
        public SelectingDialTypeOperationController() : base(WorkflowEngine.Common.OperationType.SelectingDialType) { }

        public class StartEvent : IEvent { }
        public class CanceledEvent : IEvent { }

        public class CompletedEvent : IEvent
        {
            public int NewSessionId { get; set; }
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }
        
        public async Task UpdateDialType(IDispatcher dispatcher, ConsoleState state, DialType dialType, TaskChoiceMode? originalTaskChoice)
        {
            await dispatcher.PersonService.SetDialType(dispatcher.CompanyId, dispatcher.PersonId, dialType);
            
            await dispatcher.HistoryService.AddLogoutRecord(state.SessionId);
            var sessionId = await dispatcher.HistoryService.AddLoginRecord(state.Person);
            
            if (originalTaskChoice != null)
            {
                await dispatcher.PersonService.SetSelectedTaskChoiceMode(dispatcher.CompanyId, dispatcher.PersonId, (TaskChoiceMode)originalTaskChoice);
            }
            await dispatcher.RaiseEventAsync(new CompletedEvent() {NewSessionId = sessionId});
        }
        
        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case SelectDialTypeEvent e:
                    if (state.Person.DialType != e.DialType)
                    {
                        // Need to re-detect telephony configuration if dialtype was changed
                        state.Telephony.IsDialerReloginNeeded = true;
                    }
                    state.Person.DialType = e.DialType;
                    TaskChoiceMode? originalTaskChoice = null;
                    if ((WasManualTaskChoiceEnforced(state) && e.DialType != DialType.Manual) ||
                        (WasTcpaTaskChoiceEnforced(state) && e.DialType != DialType.Assisted))
                    {
                        // Need to return "original" task choice
                        state.TaskChoice = null;
                        state.Person.TaskChoice = state.Person.TaskChoiceOriginal;
                        originalTaskChoice = state.Person.TaskChoiceOriginal;
                    }
                    scheduler.Schedule("UpdateDialType", UpdateDialType, state, e.DialType, originalTaskChoice);
                    operation.IsFinishing = true;
                    break;
                case UpdateLogoutIntentEvent e when e.Active && !operation.IsFinishing:
                    scheduler.Schedule(new CanceledEvent());
                    break;
            }
        }

        private static bool WasManualTaskChoiceEnforced(ConsoleState state)
        {
            return state.Settings.EnforceManualSelectionForCellPhonePerson && state.TaskChoice != null && state.TaskChoice.TaskChoice != state.Person.TaskChoiceOriginal;
        }

        private static bool WasTcpaTaskChoiceEnforced(ConsoleState state)
        {
            return state.Settings.EnableTCPA && state.TaskChoice != null && state.TaskChoice.TaskChoice != state.Person.TaskChoiceOriginal;
        }
}
