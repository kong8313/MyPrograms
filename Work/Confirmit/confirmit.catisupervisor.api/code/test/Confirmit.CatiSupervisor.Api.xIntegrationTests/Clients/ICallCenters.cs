using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ICallCenters
    {
        [Get("/call-centers/current")]
        Task<CallCenter> GetCurrent();
        [Get("/call-centers")]
        Task<List<BvCallCenterWithDialerIds>> GetAll();

        [Put("/call-centers/current")]
        Task<CallCenter> UpdateActiveSupervisorCurrentCallCenter();
        
        [Post("/call-centers")]
        Task<ApiResponse<BvCallCenter>> CreateCallCenter(NewCallCenterModel newCallCenterModel);

        [Put("/call-centers/{callCenterId}/assign")]
        Task<IApiResponse> AssignCurrentUserToCallCenter(int callCenterId);
    }    
}