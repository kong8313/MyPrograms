using System.Threading.Tasks;
using Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged;
using Confirmit.Cati.Agent.Handlers.DeleteCompany;
using Confirmit.Cati.Agent.xUnitTests.Stubs;
using Xunit;

namespace Confirmit.Cati.Agent.xUnitTests
{
    public class WorkersTests
    {
        [Fact]
        public async Task DeleteCompanyWorker_CallSynchronization()
        {
            var companySynchronizationService = new StubICompanySynchronizationService();
            var logger = new StubILogger<DeleteCompanyWorker>();

            var deleteCompanyWorker = new DeleteCompanyWorker(logger, companySynchronizationService);
            await deleteCompanyWorker.Execute(new DeleteCompanyMessage());

            Assert.Equal(1, companySynchronizationService.SynchronizeCallCount);
            Assert.Equal(0, companySynchronizationService.SynchronizeAllCompaniesCallCount);
        }

        [Fact]
        public async Task CompanyAddonsChangedWorker_CallSynchronization()
        {
            var companySynchronizationService = new StubICompanySynchronizationService();
            var logger = new StubILogger<CompanyAddonsChangedWorker>();

            var companyAddonsChangedWorker = new CompanyAddonsChangedWorker(logger, companySynchronizationService);
            await companyAddonsChangedWorker.Execute(new CompanyAddonsChangedMessage());

            Assert.Equal(1, companySynchronizationService.SynchronizeCallCount);
            Assert.Equal(0, companySynchronizationService.SynchronizeAllCompaniesCallCount);
        }
    }
}
