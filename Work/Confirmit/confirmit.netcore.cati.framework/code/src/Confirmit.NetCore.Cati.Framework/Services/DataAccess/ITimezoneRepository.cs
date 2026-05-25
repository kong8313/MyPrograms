using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public interface ITimezoneRepository
    {
        Task<CustomTimezone> Get(int companyId, int timezoneId);
        Task<List<CustomTimezone>> GetActiveTimezones(int companyId);
    }
}