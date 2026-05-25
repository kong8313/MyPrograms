//==== DO NOT MODIFY THIS FILE ====
using System.Threading;

namespace Confirmit.Cati.Agent;

internal interface IScopedAgentServiceWorker
{
    System.Threading.Tasks.Task ExecuteTaskAsync(
        CancellationToken cancellationToken);
}