using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Notification.Sdk.V1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public class SchedulingErrorAlertGenerator : IAlertGenerator
    {
        private readonly AlertingSettingsProvider _alertingSettingsProvider;
        private readonly IAlertQueries _alertsQueries;
        private readonly ISchedulingScriptQueries _schedulingScriptQueries;

        public SchedulingErrorAlertGenerator(
            AlertingSettingsProvider alertingSettingsProvider,
            IAlertQueries alertsQueries,
            ISchedulingScriptQueries schedulingScriptQueries)
        {
            _alertingSettingsProvider = alertingSettingsProvider;
            _alertsQueries = alertsQueries;
            _schedulingScriptQueries = schedulingScriptQueries;
        }

        public async Task<List<SupervisorAlert>> GenerateAlertsByCallCenters(int companyId, List<int> callCenterIds)
        {
            var result = new List<SupervisorAlert>();
            if (!_alertingSettingsProvider.IsSchedulingErrorAlertEnabled(companyId))
            {
                return result;
            }

            var notificationFrequency = _alertingSettingsProvider.SchedulingErrorNotificationFrequency(companyId);

            foreach (var callCenterId in callCenterIds)
            {
                var lastAlertByCallCenter = await _alertsQueries.GetAlertLastTriggerTimeByCallCenter(companyId, AlertType.SchedulingError, callCenterId);

                var timeWhenAlertCanBeTriggered = lastAlertByCallCenter + notificationFrequency;

                if (timeWhenAlertCanBeTriggered > DateTime.UtcNow)
                {
                    continue;
                }

                var notificationAlert = await GenerateAlertForCallCenter(companyId, timeWhenAlertCanBeTriggered, callCenterId);

                if (notificationAlert != null)
                {
                    result.Add(notificationAlert);
                }
            }
            return result;
        }

        private async Task<SupervisorAlert> GenerateAlertForCallCenter(int companyId, DateTime timeWhenAlertCanBeTriggered, int callCenterId)
        {
            var timePeriodForErrors = _alertingSettingsProvider.SchedulingErrorTimePeriod(companyId);
            // 1 minute to account for CatiAgent running this code every 1 minute and not instantly after Scheduling error
            var timePeriodForAlertTriggering = (DateTime.UtcNow - timePeriodForErrors).AddMinutes(-1);
            // We don't count errors happened during alert delay so we have to pick from 2 options whichever is bigger
            var timeOfFirstError = timeWhenAlertCanBeTriggered > timePeriodForAlertTriggering ? timeWhenAlertCanBeTriggered : timePeriodForAlertTriggering;
            // With callCentersId
            var lastErrors = await _schedulingScriptQueries.GetErrorsTimestampsStartingFromDate(companyId, timeOfFirstError, callCenterId);

            var minimumNumberOfErros = _alertingSettingsProvider.MinNumberOfSchedulingErrors(companyId);

            var isEnoughErrorsInsideTimePeriod = IsEnoughErrorsInsideTimePeriod(lastErrors, minimumNumberOfErros, timePeriodForErrors);

            if (!isEnoughErrorsInsideTimePeriod)
            {
                return null;
            }

            var schedulingScriptsWithErrors = lastErrors.Select(x => x.scheduleName).Distinct();

            return new SupervisorAlert()
            {
                MarkdownMessage = $"Multiple scheduling errors occurring - please investigate immediately (by checking the scheduling error log). Scheduling scripts with errors: \"{string.Join("\", \"", schedulingScriptsWithErrors)}\"",
                Subject = "Scheduling Error(s) occured",
                Topic = "Supervisor alert",
                Importance = MessageImportance.High,
                AlertType = AlertType.SchedulingError,
                CallCenterId = callCenterId,
            };
        }

        private bool IsEnoughErrorsInsideTimePeriod(List<(DateTime timestamp, string scheduleName)> lastErrors, int minimumNumberOfErros, TimeSpan schedulingErrorTimePeriod)
        {
            if (lastErrors.Count < minimumNumberOfErros)
            {
                return false;
            }

            // lastErrors are ordered
            for (int i = 0; i <= lastErrors.Count - minimumNumberOfErros; i++)
            {
                if (lastErrors[i + minimumNumberOfErros - 1].timestamp - lastErrors[i].timestamp <= schedulingErrorTimePeriod)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
