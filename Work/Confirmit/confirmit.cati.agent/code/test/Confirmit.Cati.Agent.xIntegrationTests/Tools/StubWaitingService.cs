using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;

namespace Confirmit.Cati.Agent.xIntegrationTests.Tools;

public class StubWaitingService : IWaitingService
{
    public async Task<bool> Wait(TimeSpan period, CancellationToken cancellationToken)
    {
        await Task.Delay(1, cancellationToken);
        return true;
    }
}