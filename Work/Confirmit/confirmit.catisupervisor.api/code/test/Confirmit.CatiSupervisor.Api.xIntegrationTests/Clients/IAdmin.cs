using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IAdmin
    {
        [Put("/admin/companies")]
        Task<HttpResponseMessage> InitializeInstance(CompanyListItem company);

        [Put("/admin/companies/{id}/settings")]
        Task<HttpResponseMessage> UpdateCompanySettings(int id, CatiCompanySettings settings);

        [Get("/admin/settings/{name}")]
        Task<string> GetSetting(string name);

        [Put("/admin/settings/{name}")]
        Task<HttpResponseMessage> SetSetting(string name, [Body(BodySerializationMethod.Serialized)] string value);

        [Get("/admin/settings")]
        Task<IApiResponse<Setting[]>> GetSettings([Query(CollectionFormat.Csv)] string settingNames);

        [Put("/admin/settings")]
        Task<HttpResponseMessage> SetSettings([Body(BodySerializationMethod.Serialized)] Setting[] settings);

        [Delete("/admin/companies/{id}/database")]
        Task<HttpResponseMessage> RemoveCatiInstanceDatabase(int id);
    }
}