using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class MonitoringSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;

        public MonitoringSettingsProvider(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }

        public bool AllowCoachingMode(int companyId)
        {
            return _systemSettingsCache.Get("Monitoring.AllowCoachingMode", companyId, bool.Parse);
        }

        public bool AllowBargingMode(int companyId)
        {
            return _systemSettingsCache.Get("Monitoring.AllowBargingMode", companyId, bool.Parse);
        }
    }
}
