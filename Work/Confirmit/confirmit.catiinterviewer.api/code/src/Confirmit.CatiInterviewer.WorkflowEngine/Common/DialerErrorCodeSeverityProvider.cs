using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common;

public static class DialerErrorCodeSeverityProvider
{
    private static readonly DialerErrorCode[] _warningErrorCodes = {
        DialerErrorCode.Restarted, DialerErrorCode.UnknownAgent, DialerErrorCode.WrongAgentState,
        DialerErrorCode.AgentAlreadyLoggedIn, DialerErrorCode.UnknownSupervisor, DialerErrorCode.UnknownCampaign, DialerErrorCode.InvalidDialingMode,
        DialerErrorCode.InvalidExtension, DialerErrorCode.InvalidPhoneNumber, DialerErrorCode.PhoneNumberAlreadyInUse, DialerErrorCode.ResourceAlreadyInUse,
        DialerErrorCode.ResourceNotFound, DialerErrorCode.AgentIsNotLoggedin, DialerErrorCode.AgentAlreadyBeingMonitored, DialerErrorCode.MonitoringIsAlreadyStarted
    };

    private static readonly HashSet<string> _warningErrorCodesSet;

    static DialerErrorCodeSeverityProvider()
    {
        _warningErrorCodesSet = _warningErrorCodes.Select(x => x.ToString()).ToHashSet();
    }

    public static bool IsWarningErrorCode(string dialerErrorCode)
    {
        return _warningErrorCodesSet.Contains(dialerErrorCode);
    }
}