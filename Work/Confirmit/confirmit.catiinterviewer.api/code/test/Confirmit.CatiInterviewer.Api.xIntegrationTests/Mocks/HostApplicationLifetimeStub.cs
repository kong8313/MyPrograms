using System.Threading;
using Microsoft.Extensions.Hosting;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Mocks;

public class HostApplicationLifetimeStub: IHostApplicationLifetime
{
    public void StopApplication()
    {
    }

    public CancellationToken ApplicationStarted { get; }
    public CancellationToken ApplicationStopping { get; }
    public CancellationToken ApplicationStopped { get; }
}
