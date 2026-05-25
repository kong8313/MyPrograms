using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations
{
    public class LoginOperationController : BaseOperationController<LoginOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState { }
        public class StartEvent : IEvent
        {
            public PersonInfo Person { get; }

            public StartEvent(PersonInfo person)
            {
                Person = person;
            }
        }

        public class CompletedEvent : IEvent
        {
            public int SessionId { get; }
            public CallCenterInfo CallCenter { get; }

            public CompletedEvent(int sessionId, CallCenterInfo callCenter)
            {
                SessionId = sessionId;
                CallCenter = callCenter;
            }
        }

        public LoginOperationController() : base(WorkflowEngine.Common.OperationType.Login)
        {
        }

        public static OperationStarter<State> Create(PersonInfo person)
        {
            return new OperationStarter<State>(new StartEvent(person));
        }

        private static async Task Login(IDispatcher dispatcher, PersonInfo person, bool shouldSaveOriginalTaskChoice)
        {
            var sessionId = await dispatcher.HistoryService.AddLoginRecord(person);

            var callCenter = await dispatcher.CallCenterService.GetAsync(person.CompanyId, person.CallCenterId);

            if (shouldSaveOriginalTaskChoice)
            {
                await dispatcher.PersonService.SaveOriginalManualTaskChoice(dispatcher.CompanyId, person.Id);
            }

            await dispatcher.RaiseEventAsync(new CompletedEvent(sessionId, callCenter));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    // This is special condition for Dynata to support TCPA with Assisted and Cellphone dial types
                    bool shouldSaveOriginalTaskChoice = state.Settings.EnforceManualSelectionForCellPhonePerson || state.Settings.EnableTCPA;
                    scheduler.Schedule("Login", Login, e.Person, shouldSaveOriginalTaskChoice);
                    
                    if (shouldSaveOriginalTaskChoice)
                    {
                        state.Person.TaskChoiceOriginal = state.Person.TaskChoice;
                        state.Person.TaskChoicePermissionsOriginal = state.Person.TaskChoicePermissions;
                    }
                    break;
                case CompletedEvent e:
                    state.SessionId = e.SessionId;
                    state.CallCenter = e.CallCenter;
                    break;
            }
        }
    }
}
