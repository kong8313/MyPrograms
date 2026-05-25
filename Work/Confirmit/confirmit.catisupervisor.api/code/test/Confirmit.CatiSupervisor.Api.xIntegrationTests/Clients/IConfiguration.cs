using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IConfiguration
    {
        [Get("/configuration")]
        Task<Infrastructure.Configuration> Get(bool updateSurveyPermissions = false);

        [Post("/configuration/density")]
        Task<HttpResponseMessage> SetTableDensity([Body(BodySerializationMethod.Serialized)] string density);

        [Get("/configuration/customivrenabled")]
        Task<IApiResponse<bool>> IsCustomIvrEnabled(int companyId);

        [Get("/configuration/callhistorycustomfields")]
        Task<List<CallHistoryCustomField>> GetCallHistoryCustomFields();

        [Put("/configuration/callhistorycustomfields")]
        Task<IApiResponse> SetCallHistoryCustomFields(IEnumerable<CallHistoryCustomField> customFields);
    }
}