using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class TimeService
{
    private readonly ITimezoneService _timezoneService;

    public TimeService(ITimezoneService timezoneService)
    {
        _timezoneService = timezoneService;
    }

    public async Task<DateTime> GetCurrentLocalDateTime(int companyId)
    {
        var timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);

        return await _timezoneService.ConvertTimeFromUtc(companyId, timezoneId, DateTime.UtcNow);
    }
}