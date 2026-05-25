using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services;

public class WaitingService : IWaitingService
{
    public async Task<bool> Wait(TimeSpan period, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(period, cancellationToken);
            return true;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
    }
}