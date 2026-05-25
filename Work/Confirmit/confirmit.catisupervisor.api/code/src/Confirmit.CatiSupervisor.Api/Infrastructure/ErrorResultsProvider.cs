using Confirmit.CatiSupervisor.Api.Common;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class ErrorResultsProvider
{
    public object FiledOnDialer(DialerInfo[] dialers)
    {
        return new {
                ErrorCode = ErrorCodes.FailedOnDialer,
                Dialers = dialers
        };
    }
}