using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests
{
    public class UpdateCompanyAddOnChangedHandlerTests : IntegrationTestBase<UpdateCompanyAddOnChangedHandlerFixtureImp>, IClassFixture<UpdateCompanyAddOnChangedHandlerFixtureImp>
    {
        private readonly ICompanyQueries _companyQueries;

        public UpdateCompanyAddOnChangedHandlerTests(ITestOutputHelper outputHelper, UpdateCompanyAddOnChangedHandlerFixtureImp fixture) : base(outputHelper, fixture)
        {
            _companyQueries = GetService<ICompanyQueries>();
        }
        
        [Fact]
        public async Task AddAndRemoveAndAddCatiAddon_CatiInstanceWasInitializedAndStoppedAndInitialized()
        {
            var company = await Fixture.CreateCompany();

            try
            {
                await Fixture.AddCompanyAddon(company.Id, CompanyAddOns.Cati);

                var addons = await Fixture.GetCompanyAddons(company.Id);
                Assert.Contains(addons, x => x.Id == (int)CompanyAddOns.Cati);

                await WaitUntilCatiInstanceIsCreated(company.Id);
                await EnsureBackgroundTasksAreRunning(company.Id);

                await Fixture.DeleteCompanyAddon(company.Id, CompanyAddOns.Cati);

                addons = await Fixture.GetCompanyAddons(company.Id);
                Assert.DoesNotContain(addons, x => x.Id == (int)CompanyAddOns.Cati);

                await WaitUntilCatiInstanceIsRemoved(company.Id);

                await Fixture.AddCompanyAddon(company.Id, CompanyAddOns.Cati);

                addons = await Fixture.GetCompanyAddons(company.Id);
                Assert.Contains(addons, x => x.Id == (int)CompanyAddOns.Cati);

                await WaitUntilCatiInstanceIsCreated(company.Id);
                await EnsureBackgroundTasksAreRunning(company.Id);
            }
            finally
            {
                await Fixture.DeleteCompanyAddon(company.Id, CompanyAddOns.Cati);
            }
        }

        [Fact]
        public async Task AddCatiAddonAndRemoveCompany_CatiInstanceWasInitializedAndThenWasUninitialized()
        {
            var company = await Fixture.CreateCompany();

            await Fixture.AddCompanyAddon(company.Id, CompanyAddOns.Cati);

            var addons = await Fixture.GetCompanyAddons(company.Id);
            Assert.Contains(addons, x => x.Id == (int)CompanyAddOns.Cati);

            await WaitUntilCatiInstanceIsCreated(company.Id);

            await Fixture.DeleteCompany(company.Id);

            await WaitUntilCatiInstanceIsRemoved(company.Id);
        }
        
        private async Task EnsureBackgroundTasksAreRunning(int companyId)
        {
            const int totalSecondsToWaitForTasks = 180;
            var deadline = DateTime.UtcNow.AddSeconds(totalSecondsToWaitForTasks);

            while (DateTime.UtcNow < deadline)
            {
                var secondsToWaitForTasks = totalSecondsToWaitForTasks - (int)(deadline - DateTime.UtcNow).TotalSeconds;
                var tasksExecuted = await Fixture.GetExecutedBackgroundTasksCount(companyId,secondsToWaitForTasks);
                if (tasksExecuted > 0)
                {
                    return;
                }
                
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
            
            Assert.Fail($@"No tasks were started for company {companyId} within {totalSecondsToWaitForTasks} seconds.");
        }

        private readonly int _maxWaitTime = 300;

        private async Task WaitUntilCatiInstanceIsCreated(int companyId)
        {
            int cnt = 0;
            bool result;
            do
            {{
                await Task.Delay(1000);
                result = await _companyQueries.IsCatiInstanceExist(companyId);
                cnt++;
            }} while (!result && cnt < _maxWaitTime);

            Assert.True(cnt < _maxWaitTime, $"Cati instance for company {companyId} has not been initialized during {cnt} sec.");
        }

        private async Task WaitUntilCatiInstanceIsRemoved(int companyId)
        {
            int cnt = 0;
            bool result;
            do
            {
                await Task.Delay(1000);
                result = await _companyQueries.IsCatiInstanceExist(companyId);
                cnt++;
            } while (result && cnt < _maxWaitTime);

            Assert.True(cnt < _maxWaitTime, $"Cati instance for company {companyId} has not been uninitialized during {cnt} sec.");
        }
    }
}
