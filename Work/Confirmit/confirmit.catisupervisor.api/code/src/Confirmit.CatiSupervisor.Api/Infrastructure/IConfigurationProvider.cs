using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface IConfigurationProvider
    {
        Task<Configuration> GetConfiguration(List<string> roles);
    }
}