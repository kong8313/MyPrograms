using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryLoginGroupQueries : ILoginGroupQueries
    {
        public Task TryDeleteByPersonIdAsync(int companyId, int personId)
        {
            return Task.FromResult(0);
        }
    }
}
