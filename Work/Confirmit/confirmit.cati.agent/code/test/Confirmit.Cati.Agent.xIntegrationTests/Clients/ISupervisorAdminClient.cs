using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.xIntegrationTests.Models;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Refit;

namespace Confirmit.Cati.Agent.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISupervisorAdminClient
{
    [Put("/admin/companies")]
    Task<HttpResponseMessage> InitializeInstance(Company company);

    [Put("/admin/companies/{id}/settings")]
    Task<HttpResponseMessage> UpdateCompanySettings(int id, CatiCompanySettings settings);

    [Get("/admin/settings/{name}")]
    Task<string> GetSetting(string name);

    [Put("/admin/settings/{name}")]
    Task<HttpResponseMessage> SetSetting(string name, [Body(BodySerializationMethod.Serialized)] string value);

    [Delete("/admin/companies/{id}/database")]
    Task<HttpResponseMessage> RemoveCatiInstanceDatabase(int id);
}