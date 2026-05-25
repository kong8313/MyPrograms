using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class UpdateTaskChoiceIntentCommand : CommandController<UpdateTaskChoiceIntentEvent>
    {
        public UpdateTaskChoiceIntentCommand() : base("UpdateTaskChoiceIntent") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            // Current operation doesn't support changing task choice or dialtype
            if (!CurrentOperationIsValid(state.ActiveOperation(), state.Person.TaskChoicePermissions, state.Settings.ManualDialTypeSelection))
            {
                return false;
            }
            // Can change dial type
            if (state.Settings.ManualDialTypeSelection)
            {
                return true;
            }

            // TaskChoice choice and interviewer is not on cellphone when setting EnforceManualSelectionForCellPhonePerson is on
            if (HasPermissions(state.Person)
                && !(state.Settings.EnforceManualSelectionForCellPhonePerson && state.Person.DialType == DialType.Manual))
            {
                return true;
            }
            
            return IsTaskChoiceSurveyAssignment(state.Person);
        }

        public override bool Validate(ConsoleState state, UpdateTaskChoiceIntentEvent evt)
        {
            return true;
        }

        private bool HasPermissions(PersonInfo person)
        {
            return person.TaskChoicePermissions.Count() > 1;
        }

        private bool IsTaskChoiceSurveyAssignment(PersonInfo person)
        {
            return person.AutomaticSurveyId == null && (person.TaskChoicePermissions == TaskChoicePermissions.SurveyAssignment || person.TaskChoice == TaskChoiceMode.SurveyAssignment);
        }

        private bool CurrentOperationIsValid(ConsoleOperationState operation, TaskChoicePermissions permissions, bool manualDialTypeSelection)
        {
            return !(operation.Type == WorkflowEngine.Common.OperationType.Break
                || operation.Type == WorkflowEngine.Common.OperationType.SelectingTaskChoice
                || operation.Type == WorkflowEngine.Common.OperationType.SelectingSurvey && permissions.Count() <= 1 && !manualDialTypeSelection);
        }
    }
}
