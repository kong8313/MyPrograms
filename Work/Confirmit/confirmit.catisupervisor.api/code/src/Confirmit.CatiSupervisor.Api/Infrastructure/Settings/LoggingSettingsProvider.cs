using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class LoggingSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;

        public LoggingSettingsProvider(ISystemSettingsCache systemSettingsCache, IUserInfoProvider userInfoProvider)
        {
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
        }

        public string NotificationEmailBCC => _systemSettingsCache.Get("Email.NotificationEmailBCC", _userInfoProvider.CompanyId);
        public string FeedbackSupportEmailAddress => _systemSettingsCache.Get("Email.FeedbackSupportEmailAddress", _userInfoProvider.CompanyId);
    }
}