using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Mvc;
using Refit;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IBreakTypesService
    {
        [Post("/resources/breaktypes")]
        Task<ApiResponse<HttpContent>> AddBreakType(BvBreakType breakType);

        [Get("/resources/breaktypes")]
        Task<ApiResponse<List<BvBreakType>>> GetAllBreakTypes();
    }
}
