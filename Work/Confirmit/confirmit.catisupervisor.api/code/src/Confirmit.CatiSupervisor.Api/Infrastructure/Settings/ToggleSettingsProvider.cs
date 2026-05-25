using Confirmit.NetCore.Cati.Framework.Services;
using System;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class ToggleSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;

        public ToggleSettingsProvider(ISystemSettingsCache systemSettingsCache, IUserInfoProvider userInfoProvider)
        {
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
        }

        public bool IsCallGroupEnabled => _systemSettingsCache.Get("CallGroup.Enabled", _userInfoProvider.CompanyId, bool.Parse);
        public bool IsInboundEnabled => _systemSettingsCache.Get("Toggle.EnableInbound", _userInfoProvider.CompanyId, bool.Parse);
        public bool IsInternalTransferEnabled => _systemSettingsCache.Get("Toggle.EnableInternalTransfer", _userInfoProvider.CompanyId, bool.Parse);
        public bool IsExternalTransferEnabled => _systemSettingsCache.Get("Toggle.EnableExternalTransfer", _userInfoProvider.CompanyId, bool.Parse);
        public bool IsIvrEnabled => IsIvrEnabledForCompany(_userInfoProvider.CompanyId);
        public bool IsIvrEnabledForCompany(int companyId) => _systemSettingsCache.Get<bool>("Toggle.EnableIVR", companyId, false);
        public bool CatiAgentIvrThread(int companyId) => _systemSettingsCache.Get<bool>("Toggle.CatiAgent.IvrThread", companyId, false);
        public bool IsDesktopLoginEnabled => _systemSettingsCache.Get("Toggle.EnableDesktopConsoleLogin", _userInfoProvider.CompanyId, bool.Parse);
        public bool ShowClassicStyleButton => _systemSettingsCache.Get("Supervisor.ShowClassicStyleButton", _userInfoProvider.CompanyId, bool.Parse);
        public bool EnableAlertsConfiguration => Convert.ToBoolean(_systemSettingsCache.Get("Toggle.EnableAlertsConfiguration", _userInfoProvider.CompanyId, "False"));
        public bool IsQuotaClusteringEnabled => Convert.ToBoolean(_systemSettingsCache.Get("QuotaClustering.Enabled", _userInfoProvider.CompanyId));
        public bool IncludeOpenEndReviewTimeInInterviewDuration => _systemSettingsCache.Get("Console.IncludeOpenEndReviewTimeInInterviewDuration", _userInfoProvider.CompanyId, bool.Parse);
        public bool EnableAlertsConfigurationByCompanyId(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnableAlertsConfiguration", companyId, "False"));
        }
        public bool EnableInterviewerMetricsConfiguration => Convert.ToBoolean(_systemSettingsCache.Get("Toggle.EnableInterviewerMetricsConfiguration", _userInfoProvider.CompanyId, "False"));
        public bool IsTCPAEnabled => _systemSettingsCache.Get("Toggle.EnableTCPA", _userInfoProvider.CompanyId, bool.Parse);
        public bool EnableAgentAssistedDialling => _systemSettingsCache.Get("Toggle.EnableAgentAssistedDialling", _userInfoProvider.CompanyId, false);
        public bool EnableDesktopMonitoringConsole => Convert.ToBoolean(_systemSettingsCache.Get("Toggle.EnableDesktopMonitoringConsole", _userInfoProvider.CompanyId, "True"));

        public bool IsTCPAEnabledForCompany(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.Get("Toggle.EnableTCPA", companyId, "False"));
        }
        public bool EnableNewCallManagement => _systemSettingsCache.Get("Toggle.NewCallManagement", _userInfoProvider.CompanyId, false);
        public bool EnableHubIntegration => _systemSettingsCache.Get<bool>("Toggle.EnableHubIntegration", _userInfoProvider.CompanyId, false);
        public bool EnableCustomCallAttemptFields => Convert.ToBoolean(_systemSettingsCache.Get("Toggle.EnableCustomCallAttemptFields", _userInfoProvider.CompanyId, "False"));
    }
}
