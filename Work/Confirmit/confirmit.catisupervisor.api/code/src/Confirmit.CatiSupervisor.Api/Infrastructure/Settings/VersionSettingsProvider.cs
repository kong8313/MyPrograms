using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class VersionSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;

        public VersionSettingsProvider(ISystemSettingsCache systemSettingsCache, IUserInfoProvider userInfoProvider)
        {
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
        }

        public string ReleaseDate => _systemSettingsCache.Get("Setup.ReleaseDate", _userInfoProvider.CompanyId);
        public string ReleaseNumber => _systemSettingsCache.Get("Setup.ReleaseNumber", _userInfoProvider.CompanyId);
        public string BackendVersion => _systemSettingsCache.Get("Setup.BackendVersion", _userInfoProvider.CompanyId);
        public string InterviewerConsoleVersion => _systemSettingsCache.Get("Setup.InterviewerConsoleVersion", _userInfoProvider.CompanyId);
        public string MonitoringConsoleVersion => _systemSettingsCache.Get("Setup.MonitoringConsoleVersion", _userInfoProvider.CompanyId);
        public string BBCCVersion => _systemSettingsCache.Get("Setup.BBCCVersion", _userInfoProvider.CompanyId);
        public string InterviewerAPIVersion => _systemSettingsCache.Get("Setup.InterviewerAPIVersion", _userInfoProvider.CompanyId);
    }
}