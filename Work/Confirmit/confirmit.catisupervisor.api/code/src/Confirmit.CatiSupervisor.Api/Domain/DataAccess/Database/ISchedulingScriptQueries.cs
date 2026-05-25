using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface ISchedulingScriptQueries
    {
        Task<IEnumerable<SchedulingScript>> GetAll(int companyId);
        Task<List<(DateTime timestamp, string scheduleName)>> GetErrorsTimestampsStartingFromDate(int companyId, DateTime startFrom, int callCenterId);
        Task<string> GetName(int companyId, int scheduleId);
        Task<IEnumerable<BvScheduleErrorInfo>> GetErrorsInfoByScheduleId(int companyId, int scheduleId);
        Task<List<SchedulingScript>> SearchAsync(int companyId, string searchText);
        Task<List<BvSpShiftType_ListEntity>> GetShiftTypeList(int companyId, int scheduleId);
        Task<List<BvSpShift_ListEntity>> GetShiftList(int companyId, int scheduleId, int shiftId = 0, int timezoneId = 0);
    }
}
