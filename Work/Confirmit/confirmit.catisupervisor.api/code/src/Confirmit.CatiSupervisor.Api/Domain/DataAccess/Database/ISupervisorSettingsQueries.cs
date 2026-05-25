using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface ISupervisorSettingsQueries
    {
        Task<BvSupervisorSettings> Read(int companyId, string settingType, string userName);

        Task Write(int companyId, string settingType, string userName, string value);
    }
}