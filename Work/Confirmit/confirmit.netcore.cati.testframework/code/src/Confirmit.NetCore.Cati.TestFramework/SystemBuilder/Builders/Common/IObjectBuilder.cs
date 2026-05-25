using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common
{
    interface IObjectBuilder
    {
        Task CreateAsync();
        Task SetupAsync();
    }
}
