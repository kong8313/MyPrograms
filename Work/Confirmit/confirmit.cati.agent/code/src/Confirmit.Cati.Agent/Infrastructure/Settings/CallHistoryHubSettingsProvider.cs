using System;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.Infrastructure.Settings;

public class CallHistoryHubSettingsProvider
{
    private readonly ISystemSettingsCache _systemSettingsCache;
    public CallHistoryHubSettingsProvider(ISystemSettingsCache systemSettingsCache)
    {
        _systemSettingsCache = systemSettingsCache;
    }

    public bool EnableHubIntegration(int companyId) => _systemSettingsCache.Get("Toggle.EnableHubIntegration", companyId, "False", bool.Parse);

    public TimeSpan SyncSleepPeriod(int companyId) => _systemSettingsCache.Get("CallHistoryHub.SyncSleepPeriod", companyId, TimeSpan.Parse);

    public bool SyncEnabled(int companyId) => _systemSettingsCache.Get("CallHistoryHub.SyncEnabled", companyId, "False", bool.Parse);

}