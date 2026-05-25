using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects
{
    public interface ITelephonyErrorEvent : IEvent
    {
        DialerErrorCode TelephonyError { get; }
    }
}
