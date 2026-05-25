using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands;

public class ReturnFromTaskChoiceCommand: CommandController<ReturnFromTaskChoiceEvent>
{
    public ReturnFromTaskChoiceCommand() : base("ReturnFromTaskChoice") { }

    public override string GetEtag(ConsoleState state)
    {
        return "NoEtag";
    }

    public override bool CanExecute(ConsoleState state)
    {
        return state.ActiveOperation().Type == OperationType.SelectingTaskChoice && state.Settings.ManualDialTypeSelection;
    }

    public override bool Validate(ConsoleState state, ReturnFromTaskChoiceEvent evt)
    {
        return true;
    }
}