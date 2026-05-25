using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.NetCore.Accounts.Sdk.Models;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface IConfirmitCompanySettingsProvider
    {
        Task<bool> CompanyHasAddon(int companyId, CompanyAddOns addon);
        Task<bool> CompanyHasCallCentersAddon(int companyId);
        Task<bool> CompanyHasCatiAddon(int companyId);
        Task AddFusionInstance(int companyId);
        Task RemoveFusionInstance(int companyId);
        Task UpdateCatiCompanySettings(int companyId, CatiCompanySettings settings);
        Task<CatiCompanySettings> GetCatiCompanySettings(int companyId);
    }
}