using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.Configuration;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Dapper;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class ConfirmitCompanySettingsProvider : IConfirmitCompanySettingsProvider
    {
        private readonly IMemoryCache _cache;

        public ConfirmitCompanySettingsProvider(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<bool> CompanyHasCallCentersAddon(int companyId) => await CompanyHasAddon(companyId, CompanyAddOns.CatiCallCenters);
        public async Task<bool> CompanyHasCatiAddon(int companyId) => await CompanyHasAddon(companyId, CompanyAddOns.Cati);
        public async Task<bool> CompanyHasAddon(int companyId, CompanyAddOns addon)
        {
            var addonId = (int)addon;
            return await _cache.GetOrCreateAsync($"HasCompanyAddon.{addonId}.{companyId}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return CheckIfAddonExists(addonId, companyId);
            });
        }

        private async Task<bool> CheckIfAddonExists(int addonId, int companyId)
        {
            var connectionInfo = new ConnectInfo(Infrastructure.DatabaseConfiguration.PrimarySqlInstance, "confirm",
                Infrastructure.DatabaseConfiguration.DatabaseIdentity, "Confirmit.CatiSupervisor.Api");

            using var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo);
            var query = "SELECT COUNT(*) FROM [dbo].[addon_customer] WHERE [addon_companyid] = @CompanyId AND [addon_id] = @AddonId";
            var result =  await connection.QuerySingleAsync<int>(query, new { CompanyId = companyId, AddonId = addonId });

            return result > 0;
        }

        public async Task UpdateCatiCompanySettings(int companyId, CatiCompanySettings settings)
        {
            var connectionInfo = DbLib.GetConfirmlogConnectInfo();

            await using var cn = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo);
            var cmdText = "UPDATE [company] " +
                          "SET [TelephonyEnabled] = @TelephonyEnabled, " +
                          "[PredictiveDiallingEnabled] = @PredictiveDiallingEnabled, " +
                          "[CatiCompanyIdentifier] = @CatiCompanyIdentifier, " +
                          "[MaxConcurrentInterviewers] = @MaxConcurrentInterviewers, " +
                          "[MaxIvrAgents] = @MaxIvrAgents " +
                          "WHERE companyId=@CompanyId";

            await cn.QueryAsync(cmdText, new { CompanyId = companyId, 
                TelephonyEnabled = settings.TelephonyEnabled, 
                PredictiveDiallingEnabled = settings.PredictiveDiallingEnabled,
                CatiCompanyIdentifier = settings.CatiCompanyIdentifier,
                MaxConcurrentInterviewers = settings.MaxConcurrentInterviewers,
                MaxIvrAgents = settings.MaxIvrAgents
            });
        }

        public async Task<CatiCompanySettings> GetCatiCompanySettings(int companyId)
        {
            var connectionInfo = DbLib.GetConfirmlogConnectInfo();

            await using var cn = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo);
            
            var cmdText = "SELECT [TelephonyEnabled], " +
                          "[PredictiveDiallingEnabled], " +
                          "[CatiCompanyIdentifier], " +
                          "[MaxConcurrentInterviewers], " +
                          "[MaxIvrAgents] " +
                          "FROM [company] " +
                          "WHERE companyId=@CompanyId";
            return await cn.QueryFirstAsync<CatiCompanySettings>(cmdText, new { CompanyId = companyId });
        }

        public async Task AddFusionInstance(int companyId)
        {
            await SetFusionInstance(companyId, true);
        }

        public async Task RemoveFusionInstance(int companyId)
        {
            await SetFusionInstance(companyId, false);
        }

        private static async Task SetFusionInstance(int companyId, bool value)
        {
            var connectionInfo = DbLib.GetConfirmlogConnectInfo();

            await using var cn = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo);
            var cmdText = "UPDATE [company] " +
                          "SET [HasFusionInstance] = @Value " +
                          "WHERE companyId=@CompanyId";
            await cn.QueryAsync(cmdText, new { CompanyId = companyId, Value = value });
        }
    }
}