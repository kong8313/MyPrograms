using System;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.Infrastructure.Settings
{
    public class QuotaBalancingSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        public QuotaBalancingSettingsProvider(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }

        public TimeSpan TotalPeriod(int companyId) => _systemSettingsCache.Get("QuotaBalancing.TotalPeriod", companyId, TimeSpan.Parse);

        public TimeSpan MinDelay(int companyId) => _systemSettingsCache.Get("QuotaBalancing.MinDelay", companyId, TimeSpan.Parse);

        public int MaxCellsCount(int companyId) => _systemSettingsCache.Get("QuotaBalancing.MaxCellsCount", companyId, int.Parse);
    }
}
