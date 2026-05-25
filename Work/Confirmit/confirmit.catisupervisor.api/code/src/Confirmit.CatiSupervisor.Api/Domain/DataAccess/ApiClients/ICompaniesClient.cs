using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients
{
    [Headers(@"Accept: application/json")]
    public interface ICompaniesClient
    {
        [Get("/companies?$skip={skip}&$top={take}")]
        Task<ApiResponse<CompaniesResponse>> GetCompanies(int skip, int take);
        
        [Get("/companies/{companyId}/addons/{addOn}")]
        Task<HttpResponseMessage> CompanyHasAddOnAccess(int companyId, int addOn);
        
        [Get("/companies/{companyId}/childcati")]
        Task<List<CompanyResponseItem>> GetChildCompanies(int companyId);
    }

    public class CompaniesResponse
    {
        public List<CompanyResponseItem> Items { get; set; }
        public int TotalCount { get; set; }
    }
    
    public class CompanyListItem
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
    public class CompanyResponseItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
