using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public interface ICompanySynchronizationService
    {
        Task SynchronizeAllCompanies(CancellationToken cancellationToken);
        
        Task<bool> SynchronizeSafely(int companyId);
    }
}