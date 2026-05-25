using System.Threading.Tasks;
using Confirmit.CatiDialer.Api.Domain.Models.Api;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;

[Headers("Accept: application/json")]
public interface ICatiDialerApiClient
{
    [Get("/audiorecords/getaudiofile")]
    Task<GetAudioFileResponse> GetAudioFile(int companyId, int dialerId, string audioUrl);
}