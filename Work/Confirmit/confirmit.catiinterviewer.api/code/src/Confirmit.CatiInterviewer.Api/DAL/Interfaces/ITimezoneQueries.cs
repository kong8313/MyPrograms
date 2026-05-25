using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ITimezoneQueries
    {
        Task<IEnumerable<CustomTimezone>> GetActiveTimezones(int companyId);
        Task<TimeZoneData> GetById(int companyId, int timeZoneId);
    }
}
