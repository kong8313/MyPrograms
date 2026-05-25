using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class CallOutcomeData
{
    public CallOutcome DialerCallOutcome { get; set; }
    public string DialerCallerId { get; set; }
    public int RingTime { get; set; }
    public Dictionary<string, string> CallOutcomeMetadata { get; set; }
}