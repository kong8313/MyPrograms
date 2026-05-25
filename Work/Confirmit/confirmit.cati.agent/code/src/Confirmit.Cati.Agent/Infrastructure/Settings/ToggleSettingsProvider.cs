using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.Infrastructure.Settings
{
    public class ToggleSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        public ToggleSettingsProvider(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }
    }
}
