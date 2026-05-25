using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State;

public interface IStateWithInterviewInfo
{
    InterviewInfo Interview { get; }
}