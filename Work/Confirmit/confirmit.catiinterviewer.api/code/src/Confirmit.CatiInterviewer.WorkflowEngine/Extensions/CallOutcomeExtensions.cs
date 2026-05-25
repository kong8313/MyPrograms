using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class CallOutcomeExtensions
    {
        public static bool IsCallConnected(this CallOutcome callOutcome) => callOutcome == CallOutcome.Connected;
    }
}