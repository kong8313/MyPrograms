using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using DialerCommon;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IDialers
    {
        [Get("/dialers")]
        Task<IEnumerable<Dialer>> GetAllDialers();

        [Get("/dialers/{id}")]
        Task<Dialer> GetDialer(int id);

        [Post("/dialers")]
        Task<HttpResponseMessage> AddDialer([Body] Dialer dialer);

        [Put("/dialers")]
        Task<HttpResponseMessage> UpdateDialer([Body] Dialer dialer);

        [Delete("/dialers/{id}")]
        Task<HttpResponseMessage> DeleteDialer(int id);

        [Put("/{id}/status")]
        Task<HttpResponseMessage> ChangeDialerAvailability(int id, bool connected, bool activated);

        [Get("/dialers/{id}/features")]
        Task<IApiResponse<DialerFeatures>> GetSupportedFeatures(int id);

        [Get("/dialers/features")]
        Task<IApiResponse<DialerFeatures>> GetSupportedFeaturesForCompany(int? companyId = null);
    }
}