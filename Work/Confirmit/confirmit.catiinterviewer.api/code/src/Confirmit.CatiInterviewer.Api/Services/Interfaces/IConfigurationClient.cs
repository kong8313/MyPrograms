using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    [Headers(@"Accept: application/json")]
    public interface IConfigurationClient
    {
        [Get("/languages")]
        Task<ApiResponse<SystemLanguagesResponse>> GetSystemLanguages();
    }
}
