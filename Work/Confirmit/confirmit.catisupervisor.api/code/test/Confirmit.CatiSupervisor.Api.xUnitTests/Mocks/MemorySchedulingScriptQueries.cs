using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.Mocks
{
    public class MemorySchedulingScriptQueries : ISchedulingScriptQueries
    {
        public Task<IEnumerable<SchedulingScript>> GetAll(int companyId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<BvScheduleErrorInfo>> GetErrorsInfoByScheduleId(int companyId, int scheduleId)
        {
            throw new NotImplementedException();
        }

        public Task<List<SchedulingScript>> SearchAsync(int companyId, string searchText)
        {
            throw new NotImplementedException();
        }

        public Task<List<(DateTime timestamp, string scheduleName)>> GetErrorsTimestampsStartingFromDate(int companyId, DateTime startFrom, int callCenterId)
        {
            return Task.FromResult((new List<(DateTime timestamp, string scheduleName)>{
                (DateTime.UtcNow.AddSeconds(-5), "Scheduling Script 1"),
                (DateTime.UtcNow.AddMinutes(-5), "Scheduling Script 2"),
            }).Where(x => x.timestamp > startFrom).ToList());
        }

        public Task<string> GetName(int companyId, int scheduleId)
        {
            throw new NotImplementedException();
        }

        public Task<List<BvSpShiftType_ListEntity>> GetShiftTypeList(int companyId, int scheduleId)
        {
            throw new NotImplementedException();
        }

        public Task<List<BvSpShift_ListEntity>> GetShiftList(int companyId, int scheduleId, int shiftId = 0, int timezoneId = 0)
        {
            throw new NotImplementedException();
        }
    }
}
