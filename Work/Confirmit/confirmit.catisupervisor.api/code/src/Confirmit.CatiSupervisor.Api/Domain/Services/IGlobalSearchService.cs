using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Models;

namespace Confirmit.CatiSupervisor.Api.Services
{
    public interface IGlobalSearchService
    {
        Task<GlobalSearchResultsDto> SearchAsync(int companyId, string userName, int callCenterId, string searchText);
    }
}