using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface IVersionsProvider
    {
        IEnumerable<VersionInfo> GetAll();
    }
}
