using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services;

public interface IWaitingService
{
    Task<bool> Wait(TimeSpan period, CancellationToken cancellationToken);
}