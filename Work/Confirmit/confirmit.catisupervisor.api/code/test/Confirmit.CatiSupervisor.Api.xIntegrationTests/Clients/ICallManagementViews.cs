using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Refit;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ICallManagementViews
    {
        [Get("/callmanagement/views")]
        Task<ApiResponse<List<CallManagementView>>> Get();

        [Post("/callmanagement/views")]
        Task<ApiResponse<HttpContent>> Add([Body] CallManagementView view);

        [Put("/callmanagement/views/{viewName}")]
        Task<ApiResponse<HttpContent>> Update(string viewName,[Body] CallManagementView view);

        [Delete("/callmanagement/views/{viewName}")]
        Task<ApiResponse<HttpContent>> Delete(string viewName);
    }
}
