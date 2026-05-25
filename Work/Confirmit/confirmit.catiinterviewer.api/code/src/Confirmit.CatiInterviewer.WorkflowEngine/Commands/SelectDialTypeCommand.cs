using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureDialType;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using OperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands;

public class SelectDialTypeCommand : CommandController<SelectDialTypeEvent>
{
    public SelectDialTypeCommand() : base("SelectDialType") { }

    public override string GetEtag(ConsoleState state)
    {
        return "NoEtag";
    }

    public override bool CanExecute(ConsoleState state)
    {
        if (state.ActiveOperation().Type != OperationType.SelectingDialType)
        {
            return false;
        }
        
        var operation = state.ActiveOperation() as SelectingDialTypeOperationController.State;
        
        return operation is { IsFinishing: false };
    }

    public override bool Validate(ConsoleState state, SelectDialTypeEvent evt)
    {
        return evt.DialType == DialType.Automatic || evt.DialType == DialType.Manual || evt.DialType == DialType.Assisted;
    }
}