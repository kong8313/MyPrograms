using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.NetCore.Cati.Framework.Services;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class SettingsService
    {
        private readonly ISystemSettingsCache _systemSettingsCache;

        public SettingsService(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }

        public List<Setting> GetSettings(string[] settingNames, int companyId)
        {
            var result = new List<Setting>();

            foreach (var settingName in settingNames)
            {
                result.Add(new Setting()
                {
                    Name = settingName,
                    Value = _systemSettingsCache.GetWithNoCache(settingName, companyId)
                });
            }

            return result;
        }

        public void SetSettings(Setting[] settings, int companyId)
        {
            foreach (var setting in settings)
            {
                _systemSettingsCache.Set(setting.Name, setting.Value, companyId);
            }
        }
    }
}
