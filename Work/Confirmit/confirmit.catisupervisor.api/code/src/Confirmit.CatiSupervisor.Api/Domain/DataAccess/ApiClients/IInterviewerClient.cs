using System.Collections.Generic;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients
{
    [Headers(@"Accept: application/json")]
    public interface IInterviewerClient
    {
        [Get("/companies?$skip={skip}&$top={take}")]
        Task<ApiResponse<List<CompanyListItem>>> GetCompanies(int skip, int take);
    }
}
