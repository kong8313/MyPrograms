using Confirmit.NetCore.Cati.Framework.Services;
using System;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class AlertingSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;

        public AlertingSettingsProvider(ISystemSettingsCache systemSettingsCache)
        {
            _systemSettingsCache = systemSettingsCache;
        }

        public bool IsSchedulingErrorAlertEnabled(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.Get("Alerting.SchedulingErrors.IsAlertEnabled", companyId, "False"));
        }

        public TimeSpan SchedulingErrorNotificationFrequency(int companyId)
        {
            return TimeSpan.Parse(_systemSettingsCache.Get("Alerting.SchedulingErrors.NotificationFrequency", companyId));
        }

        public int MinNumberOfSchedulingErrors(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.SchedulingErrors.NumberOfErrors", companyId, int.Parse);
        }

        public TimeSpan SchedulingErrorTimePeriod(int companyId)
        {
            return TimeSpan.Parse(_systemSettingsCache.Get("Alerting.SchedulingErrors.TimePeriod", companyId));
        }

        public bool IsNoCallsAlertEnabled(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.Get("Alerting.NoCalls.IsAlertEnabled", companyId, "False"));
        }

        public TimeSpan NoCallsNotificationFrequency(int companyId)
        {
            return TimeSpan.Parse(_systemSettingsCache.Get("Alerting.NoCalls.NotificationFrequency", companyId));
        }

        public int MinNumberOfInterviewersInNoCallsState(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.NoCalls.NumberOfInterviewers", companyId, int.Parse);
        }

        public int MinDurationOfNoCallsStateInMinutes(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.NoCalls.NumberOfMinutes", companyId, int.Parse);
        }

        public string[] NoCallsExcludedInterviewerGroups(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.NoCalls.ExcludedInterviewerGroups", companyId).Split(",").Select(x => x.Trim()).ToArray();
        }

        public bool IsWaitingStateAlertEnabled(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.Get("Alerting.WaitingState.IsAlertEnabled", companyId, "False"));
        }

        public TimeSpan WaitingStateNotificationFrequency(int companyId)
        {
            return TimeSpan.Parse(_systemSettingsCache.Get("Alerting.WaitingState.NotificationFrequency", companyId));
        }

        public int MinNumberOfInterviewersInWaitingState(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.WaitingState.NumberOfInterviewers", companyId, int.Parse);
        }

        public int MinDurationOfWaitingStateInMinutes(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.WaitingState.NumberOfMinutes", companyId, int.Parse);
        }

        public string[] WaitingStateExcludedInterviewerGroups(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.WaitingState.ExcludedInterviewerGroups", companyId).Split(",").Select(x => x.Trim()).ToArray();
        }

        public bool IsSelectingStateAlertEnabled(int companyId)
        {
            return Convert.ToBoolean(_systemSettingsCache.Get("Alerting.SelectingState.IsAlertEnabled", companyId, "False"));
        }

        public TimeSpan SelectingStateNotificationFrequency(int companyId)
        {
            return TimeSpan.Parse(_systemSettingsCache.Get("Alerting.SelectingState.NotificationFrequency", companyId));
        }

        public int MinNumberOfInterviewersInSelectingState(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.SelectingState.NumberOfInterviewers", companyId, int.Parse);
        }

        public int MinDurationOfSelectingStateInMinutes(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.SelectingState.NumberOfMinutes", companyId, int.Parse);
        }

        public string[] SelectingStateExcludedInterviewerGroups(int companyId)
        {
            return _systemSettingsCache.Get("Alerting.SelectingState.ExcludedInterviewerGroups", companyId).Split(",").Select(x => x.Trim()).ToArray();
        }
    }
}
