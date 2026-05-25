using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.Infrastructure.Settings
{
    public class AppointmentAlertSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        public AppointmentAlertSettingsProvider(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }

        public int ShortInterval(int companyId) => _systemSettingsCache.Get("AppointmentAlert.ShortInterval", companyId, int.Parse);

        public int LongInterval(int companyId) => _systemSettingsCache.Get("AppointmentAlert.LongInterval", companyId, int.Parse);
    }
}
