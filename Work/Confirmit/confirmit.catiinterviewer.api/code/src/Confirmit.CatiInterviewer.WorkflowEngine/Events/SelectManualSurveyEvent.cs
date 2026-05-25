using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events;

public class SelectManualSurveyEvent: IEvent
{
    public SurveyInfo Survey { get; set; }
}