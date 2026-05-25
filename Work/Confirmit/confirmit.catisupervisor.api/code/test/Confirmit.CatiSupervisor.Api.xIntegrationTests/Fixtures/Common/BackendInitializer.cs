using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

public static class BackendInitializer
{
    private static readonly SemaphoreSlim SemaphoreSlim = new SemaphoreSlim(1, 1);
    
    public static async Task<int> OnTestStart(FixtureImp fixture)
    {
        await SemaphoreSlim.WaitAsync();
        try
        {
            using (fixture.CreateScope(fixture.Admin))
            {
                var companyId = (await fixture.ServiceProvider.GetService<IConfirmitAccountsClient>()
                    .GetCompanyByNameAsync(fixture.TestCompanyName)).Id;
                await fixture.ServiceProvider.GetService<MultimodeInstanceService>()
                    .CreateCompanyInCatiIfNeededAsync(companyId, new  Company { Name = fixture.TestCompanyName });
                return companyId;
            }
        }
        finally
        {
            SemaphoreSlim.Release();
        }
    }
}