using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SelectSurveyEvent : IEvent
    {
        public string ProjectId { get; set; }
    }
}
