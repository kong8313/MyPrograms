using System.Threading.Tasks;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using SupervisorServiceTestFramework;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common
{
    public class TestBuilder
    {
        public IServiceScope Scope { get; }
        public IUserContext UserContext { get; }
        public supervisorServiceClient SupervisorService { get; }
        public IManagementService ManagementService { get; }
        public int CompanyId { get; }

        internal ICatiSupervisorClient SupervisorApi { get; }
        internal IConfirmitAccountsClient ConfirmitAccountsClient { get; }

        private TestBuilder(IServiceScope scope, IUserContext userContext, IConfirmitAccountsClient confirmitAccountsClient, int companyId)
        {
            Scope = scope;
            UserContext = userContext;

            ConfirmitAccountsClient = confirmitAccountsClient;
            CompanyId = companyId;
            var catiWebServices = scope.GetService<CatiWebServices>();
            SupervisorService = catiWebServices.GetMultimodeSupervisorService(CompanyId);
            ManagementService = catiWebServices.GetMultimodeManagementService(CompanyId);
            SupervisorApi = Scope.GetService<ICatiSupervisorClient>();
        }

        public static async Task<TestBuilder> Create(IServiceScope scope, IUserContext userContext, string companyName)
        {
            var confirmitAccountsClient = scope.GetService<IConfirmitAccountsClient>();
            var companyId = (await confirmitAccountsClient.GetCompanyByNameAsync(companyName)).Id;
            
            return new TestBuilder(scope, userContext, confirmitAccountsClient, companyId);
        }
    }
}