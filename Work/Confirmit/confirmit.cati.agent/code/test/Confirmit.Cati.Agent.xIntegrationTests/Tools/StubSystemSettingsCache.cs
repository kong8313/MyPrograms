using System;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.xIntegrationTests.Tools;

public class StubSystemSettingsCache : ISystemSettingsCache
{
    public TimeSpan QuotaBalancingTotalPeriod { get; set; }
    public TimeSpan QuotaBalancingMinDelay { get; set; }
    public Boolean EnableHubIntegration { get; set; }
    public TimeSpan SyncSleepPeriod { get; set; }
    public Boolean SyncEnabled { get; set; }
    public int QuotaBalancingMaxCellsCount { get; set; }

    public StubSystemSettingsCache()
    {
        QuotaBalancingTotalPeriod = TimeSpan.FromMinutes(10);
        QuotaBalancingMinDelay = TimeSpan.FromMinutes(1);
        QuotaBalancingMaxCellsCount = 10;
        EnableHubIntegration = false;
        SyncEnabled = false;
        SyncSleepPeriod = TimeSpan.FromMinutes(5);
    }

    public string Get(string name, int companyId)
    {
        switch (name)
        {
            case "QuotaBalancing.TotalPeriod":
                return QuotaBalancingTotalPeriod.ToString();
            case "QuotaBalancing.MinDelay":
                return QuotaBalancingMinDelay.ToString();
            case "QuotaBalancing.MaxCellsCount":
                return QuotaBalancingMaxCellsCount.ToString();
            case "CallHistoryHub.SyncSleepPeriod":
                return SyncSleepPeriod.ToString();
            default:
                throw new Exception("Not supported parameter {name}");
        }
    }

    public string Get(string name, int companyId, string defaultValue)
    {
        throw new NotImplementedException();
    }

    public void Set(string name, string value, int companyId)
    {
        throw new NotImplementedException();
    }

    public string GetWithNoCache(string name, int companyId)
    {
        return Get(name, companyId);
    }

    public string GetWithNoCache(string name, int companyId, string defaultValue)
    {
        throw new NotImplementedException();
    }

    public T Get<T>(string name, int companyId, Func<string, T> parser)
    {
        return parser(Get(name, companyId));
    }

    public T Get<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
    {    
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Setting name cannot be null or empty.", nameof(name));

        if (parser == null)
            throw new ArgumentNullException(nameof(parser));

        string value = defaultValue;
        switch (name)
        {
            case "Toggle.EnableHubIntegration":
                value = EnableHubIntegration.ToString();
                break;

            case "CallHistoryHub.SyncSleepPeriod":
                value = SyncSleepPeriod.ToString();
                break;

            case "CallHistoryHub.SyncEnabled":
                value = SyncEnabled.ToString();
                break;

            default:
                value = defaultValue; // fallback
                break;
        }

        return parser(value);
    }

    public T GetWithNoCache<T>(string name, int companyId, Func<string, T> parser)
    {
        return parser(Get(name, companyId));
    }

    public T GetWithNoCache<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
    {
        throw new NotImplementedException();
    }

    public T GetWithNoCache<T>(string name, int companyId, T defaultValue)
    {
        throw new NotImplementedException();
    }

    public T Get<T>(string name, int companyId, T defaultValue)
    {
        throw new NotImplementedException();
    }

    public void SetVersion(AppType appType, string value)
    {
        throw new NotImplementedException();
    }
}