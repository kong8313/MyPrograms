using System;
using Confirmit.CatiSupervisor.Api.Common.Constants;

namespace Confirmit.CatiSupervisor.Api.Common;

public class UserMessageException : Exception
{
    public string FailedRequestReason { get; set; }

    public UserMessageException()
    {
    }

    public UserMessageException(string message, string reason)
        : base(message)
    {
        FailedRequestReason = reason;
    }
}