using System;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface ICompanyInstanceManager
    {
        Task<Boolean> IsMultimodeInstanceInitialized();

        Task InitializeMultimodeInstance(int companyId);

        Task DeinitializeMultimodeInstance(int companyId);

        Task RemoveCatiInstanceDatabase(int companyId);
    }
}