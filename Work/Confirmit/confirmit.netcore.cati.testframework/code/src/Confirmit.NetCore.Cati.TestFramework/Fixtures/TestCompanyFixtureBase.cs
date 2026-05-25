using System.Threading.Tasks;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.NetCore.Cati.TestFramework.Fixtures
{
    public abstract class TestCompanyFixtureBase : FixtureBase
    {
        private MultimodeInstanceService _multimodeInstanceService;
        private IConfiguration _configuration;
        private IConfirmitAccountsClient _confirmitAccountsClient;

        public override string Scope { get; } = "";

        public virtual string TestCompanyName => "TestCompany";
        public int CompanyId { get; private set; }

        protected override void AddLocalServices(IServiceCollection services)
        {
            SystemBuilder.TestDataExtensions.Initialize(services);
        }

        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            _multimodeInstanceService = ServiceProvider.GetRequiredService<MultimodeInstanceService>();
            _configuration = ServiceProvider.GetService<IConfiguration>();
            _confirmitAccountsClient = ServiceProvider.GetRequiredService<IConfirmitAccountsClient>();

            await CreteTestCompany();
        }

        public override async Task DisposeAsync()
        {
            if (NeedToRemoveTestCompany())
            {
                await RemoveTestCompany();
            }

            await base.DisposeAsync();
        }

        private bool NeedToRemoveTestCompany()
        {
            var adjustedCompanyName = Converter.AdjustCompanyName(_configuration, TestCompanyName);
            return adjustedCompanyName != TestCompanyName;
        }

        private async Task RemoveTestCompany()
        {
            var adjustedCompanyName = Converter.AdjustCompanyName(_configuration, TestCompanyName);
            var userContext = await SystemBuilder.TestDataExtensions.GetAdminUserContextInTestCompanyAsync(this, adjustedCompanyName);

            using (CreateScope(userContext))
            {
                await _multimodeInstanceService.RemoveCatiCompany(CompanyId);
            }
        }

        private async Task CreteTestCompany()
        {
            var adjustedCompanyName = Converter.AdjustCompanyName(_configuration, TestCompanyName);
            var userContext = await SystemBuilder.TestDataExtensions.GetAdminUserContextInTestCompanyAsync(this, adjustedCompanyName);

            using (CreateScope(userContext))
            {
                CompanyId = (await _confirmitAccountsClient.GetCompanyByNameAsync(adjustedCompanyName)).Id;
                await _multimodeInstanceService.CreateCompanyInCatiIfNeededAsync(CompanyId, new Company { Name = adjustedCompanyName });
            }
        }
    }
}