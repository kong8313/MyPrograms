using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State;

public interface IStateWithSurveyInfo
{
    SurveyInfo Survey { get; }
};