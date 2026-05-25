using System.Threading.Tasks;
using Refit;

namespace Confirmit.Cati.Agent.Domain.DataAccess.ApiClients;

[Headers("Accept: application/json")]
public interface IFeatureToggleClient
{
    [Get("/featuretoggles/{toggle}")]
    Task<FeatureToggleAccessResult> FeatureToggleAccess(string toggle);
}