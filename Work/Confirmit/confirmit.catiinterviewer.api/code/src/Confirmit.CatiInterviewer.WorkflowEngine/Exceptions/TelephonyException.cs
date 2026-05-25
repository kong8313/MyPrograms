using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Exceptions
{
    public class TelephonyException : Exception
    {
        public DialerErrorCode Result { get; }

        public TelephonyException(string message, DialerErrorCode result) : base(message)
        {
            Result = result;
        }
    }
}
