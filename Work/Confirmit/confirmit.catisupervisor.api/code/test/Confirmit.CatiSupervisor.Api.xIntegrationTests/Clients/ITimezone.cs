using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Refit;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ITimezoneService
    {
        [Post("/timezones/{timezoneId}/active")]
        Task ActivateTimezone(int timezoneId);

        [Get("/timezones/{timezoneId}")]
        Task<CustomTimezone> GetTimezone(int timezoneId);

        [Get("/timezones")]
        Task<List<CustomTimezone>> GetActiveTimezones();
    }
}
