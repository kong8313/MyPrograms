using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services;

public interface IHubSynchronizationService
{
    Task SynchronizeHubs(int companyId);
}