using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.Configuration.Bootstrap;
using Confirmit.Databases;
using Confirmit.Locking;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Microsoft.Extensions.Options;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class CompanyInstanceManager : ICompanyInstanceManager
    {
        private readonly UrlSettingsProvider _urlSettingsProvider;
        private readonly ICompaniesProvider _companiesProvider;
        private readonly IConfirmitCompanySettingsProvider _confirmitCompanySettingsProvider;
        private readonly CompanyInstanceQueries _companyInstanceQueries;
        private readonly ActivityLogService _activityLog;
        private readonly IUserInfoProvider _userInfoProvider;

        private const int DefaultWaitingTime = 60;

        public CompanyInstanceManager(
            ICompaniesProvider companiesProvider,
            IConfirmitCompanySettingsProvider confirmitCompanySettingsProvider,
            CompanyInstanceQueries companyInstanceQueries,
            ActivityLogService activityLog,
            IOptions<UrlSettingsProvider> urlSettings,
            IUserInfoProvider userInfoProvider)
        {
            _companiesProvider = companiesProvider;
            _confirmitCompanySettingsProvider = confirmitCompanySettingsProvider;
            _companyInstanceQueries = companyInstanceQueries;
            _activityLog = activityLog;
            _userInfoProvider = userInfoProvider;
            _urlSettingsProvider = urlSettings.Value;
        }

        public async Task<Boolean> IsMultimodeInstanceInitialized()
        {
            return await _companyInstanceQueries.IsMultimodeInstanceInitialized(_userInfoProvider.CompanyId);
        }

        public async Task InitializeMultimodeInstance(int companyId)
        {
            using var appLock = await new AppLockFactory().CreateLockAsync(
                "CompanyInstanceManager.InitializeMultimodeInstance", companyId.ToString(),
                AppLockAsync.LockType.Exclusive, DbLib.GetCatiDefaultConnectInfo(), CancellationToken.None, 360);
            try
            {
                if (!await _companyInstanceQueries.IsMultimodeInstanceInitialized(companyId))
                {
                    await InitializeMultimodeInstanceInternal(companyId);
                }
            }
            finally
            {
                await appLock.Release(CancellationToken.None);
            }
        }

        private async Task InitializeMultimodeInstanceInternal(int companyId)
        {
            await new MultimodeService(_urlSettingsProvider.ClusterSuffix).InitializeMultimodeInstanceAsync(companyId);
            await _confirmitCompanySettingsProvider.AddFusionInstance(companyId);

            if (BootstrapConfig.IsContainerEnvironment)
            {
                await _companiesProvider.WaitUntilBackendContainerReady(companyId);
            }
            else
            {
                await _companiesProvider.WaitUntilBackendServicesAreRunningOnAllServers(companyId);
            }

            await Task.Delay(5000); // WCF services may not be started yet when BvStartedServices table is populated
        }

        public async Task DeinitializeMultimodeInstance(int companyId)
        {
            if (await _companyInstanceQueries.IsMultimodeInstanceInitialized(companyId))
            {
                await new MultimodeService(_urlSettingsProvider.ClusterSuffix).DeinitializeMultimodeInstanceAsync(companyId);
                await _confirmitCompanySettingsProvider.RemoveFusionInstance(companyId);

                await _companiesProvider.WaitUntilBackendServicesAreRemovedOnAllServers(companyId);
            }
        }

        public async Task RemoveCatiInstanceDatabase(int companyId)
        {
            var serverId = await _companyInstanceQueries.GetCatiDatabaseServerId(companyId);
            if (serverId != null)
            {
                var evt = new RemoveCatiInstanceDatabaseEvent(companyId);

                await _companyInstanceQueries.RemoveCatiInstanceDatabase(serverId.Value, companyId);

                await WaitUntilCatiDatabaseRemoved(serverId.Value, companyId);

                await _activityLog.SaveAsync(evt);
            }

            await _companyInstanceQueries.RemoveCatiDatabaseFromCleanupList(companyId);
        }

        private async Task WaitUntilCatiDatabaseRemoved(int serverId, int companyId)
        {
            var deadlineTime = DateTime.UtcNow.AddSeconds(DefaultWaitingTime);

            while (DateTime.UtcNow < deadlineTime)
            {
                if (!await _companyInstanceQueries.IsCatiDatabaseExist(serverId, companyId))
                {
                    return;
                }

                await Task.Delay(1000);
            }

            throw new Exception($"CATI database was not removed, companyId: {companyId}");
        }
    }
}