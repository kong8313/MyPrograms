using System;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class SystemSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;

        public SystemSettingsProvider(ISystemSettingsCache systemSettingsCache, IUserInfoProvider userInfoProvider)
        {
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
        }

        public string AuthoringWebServiceUrl => _systemSettingsCache.Get("WebServiceUrl.Authoring", _userInfoProvider.CompanyId);
        public bool ConsoleMessaging => Convert.ToBoolean(_systemSettingsCache.Get("Console.EnableMessageFormToolbarButton", _userInfoProvider.CompanyId));
        public bool ConsoleTwoWayMessaging => Convert.ToBoolean(_systemSettingsCache.Get("Console.EnableTwoWayMessaging", _userInfoProvider.CompanyId));
        public string DeferredMonitoringTableCleanupExpirationPeriod => _systemSettingsCache.Get("RoutineMaintenance.Actions.PersonDeferredMonitoringTableCleanup.ExpirationPeriod", _userInfoProvider.CompanyId);
        public bool SurveysListOldStyleEnabled => Convert.ToBoolean(_systemSettingsCache.Get("Supervisor.SurveysListOldStyleEnabled", _userInfoProvider.CompanyId, "True"));
        public int RecordedInterviewsMaxSaved => _systemSettingsCache.Get("RecordedInterviews.MaxSaved", _userInfoProvider.CompanyId, int.Parse);
        public string ReviewerSessionUrlTemplate => _systemSettingsCache.Get("Reviewer.SessionUrlTemplate", _userInfoProvider.CompanyId);
        public bool EnableScriptErrorsLogging => Convert.ToBoolean(_systemSettingsCache.Get("Supervisor.EnableScriptErrorsLogging", _userInfoProvider.CompanyId, "False"));
        public bool CallGroupEnabled => _systemSettingsCache.Get("CallGroup.Enabled", _userInfoProvider.CompanyId, bool.Parse);
        public string DefaultSurveyDialerParameters
        {
            get => _systemSettingsCache.Get("Dialer.DefaultSurveyParameters", _userInfoProvider.CompanyId);
            set => _systemSettingsCache.Set("Dialer.DefaultSurveyParameters", value, _userInfoProvider.CompanyId);
        }
        public string DialerSettingsTemplatesJson => _systemSettingsCache.Get("Dialer.SettingsTemplatesJson", _userInfoProvider.CompanyId);
        public int LinkedInterviewsLimit => _systemSettingsCache.Get("Console.LinkedInterviewsLimit", _userInfoProvider.CompanyId, int.Parse);
        public int MaxQuestionsPerQuota => _systemSettingsCache.Get("Quotas.MaxQuestionsPerQuota", _userInfoProvider.CompanyId, int.Parse);
        public Domain.Services.Quota.FcdAlgorithmType FcdAlgorithmType => (Domain.Services.Quota.FcdAlgorithmType)_systemSettingsCache.Get("FCD.BehaviorType", _userInfoProvider.CompanyId, int.Parse);
        public bool UseNewDialerApi => _systemSettingsCache.Get<bool>("Toggle.UseNewDialerApi", _userInfoProvider.CompanyId, false);
        public int CallManagementPageSize => _systemSettingsCache.Get<int>("CallManagement.PageSize", _userInfoProvider.CompanyId, 100);
        public int CallHistoryHubRetentionPeriod => _systemSettingsCache.Get<int>("CallHistoryHub.RetentionPeriod", _userInfoProvider.CompanyId, 180);
        public string AttributesList => _systemSettingsCache.Get("InterviewerProperties.AttributesList", _userInfoProvider.CompanyId, string.Empty);
    }
}
