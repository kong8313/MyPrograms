using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;

namespace Confirmit.Cati.Agent.xIntegrationTests.Fixtures;

public class UpdateCompanyAddOnChangedHandlerFixtureImp : FixtureImp
{
    public async Task AddCompanyAddon(int companyId, CompanyAddOns addon)
    {
        using var scope = CreateScope(AdminContext);
        var client = scope.GetService<IConfirmitAccountsClient>();
        await client.AddCompanyAddOnAsync(companyId, addon);
    }

    public async Task DeleteCompanyAddon(int companyId, CompanyAddOns addon)
    {
        using var scope = CreateScope(AdminContext);
        var client = scope.GetService<IConfirmitAccountsClient>();

        await client.DeleteCompanyAddOnAsync(companyId, addon);
    }

    public async Task<AddOn[]> GetCompanyAddons(int companyId)
    {
        using var scope = CreateScope(AdminContext);
        var client = scope.GetService<IConfirmitAccountsClient>();

        return (await client.GetCompanyAddOnsAsync(companyId)).Items.ToArray();
    }

    public async Task<int> GetExecutedBackgroundTasksCount(int companyId, int secondsToWaitForTasks)
    {
        var sql = $@"SELECT COUNT(*) 
                    FROM CatiManagementActivity 
                    WHERE CompanyId = @CompanyId 
                    AND StartTime > DATEADD(SECOND, -{secondsToWaitForTasks}, GETUTCDATE())
                    AND EventTypeName IN ('AppointmentAlertThreadEvent', 'AlertThreadEvent', 'AlertNotificationThreadEvent')";
        
        await using var connection = new SqlConnectionProvider().GetConfirmlogConnection();

        var result = await connection.QuerySingleAsync<int>(sql, new { CompanyId = companyId });

        return result;
    }
}