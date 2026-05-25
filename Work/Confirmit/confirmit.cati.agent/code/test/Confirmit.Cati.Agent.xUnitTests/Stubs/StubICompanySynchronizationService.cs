using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    public class StubICompanySynchronizationService : ICompanySynchronizationService
    {
        public int SynchronizeAllCompaniesCallCount { get; private set; }
        public int SynchronizeCallCount { get; private set; }

        public StubICompanySynchronizationService()
        {
            SynchronizeAllCompaniesCallCount = 0;
            SynchronizeCallCount = 0;
        }

        public Task SynchronizeAllCompanies(CancellationToken cancellationToken)
        {
            SynchronizeAllCompaniesCallCount++;
            return new TaskFactory().StartNew(() => { });
        }

        public Task<bool> SynchronizeSafely(int companyId)
        {
            SynchronizeCallCount++;
            return Task.FromResult(true);
        }
    }
}