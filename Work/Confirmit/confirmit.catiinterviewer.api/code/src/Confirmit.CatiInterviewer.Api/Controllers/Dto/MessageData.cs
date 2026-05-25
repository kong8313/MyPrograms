using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using System.Collections.Generic;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class MessageData
    {
        public Severity Severity { get; set; }
        public string Message { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
    }
}
