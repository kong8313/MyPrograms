using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common
{
    public interface ICommandController
    {
        string Type { get; }
        EventCommand Parse(string etag, string body);
        string GetEtag(ConsoleState state);
        bool CanExecute(ConsoleState state);
        bool Validate(ConsoleState state, IEvent evt);
    }
}