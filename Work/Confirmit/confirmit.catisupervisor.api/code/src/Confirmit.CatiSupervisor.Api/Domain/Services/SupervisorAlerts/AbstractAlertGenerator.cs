using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public abstract class AbstractAlertGenerator : IAlertGenerator
    {
        protected string _alertType;
        protected AlertingSettingsProvider _alertingSettingsProvider;

        private readonly IAlertQueries _alertsQueries;

        public AbstractAlertGenerator(IAlertQueries alertsQueries)
        {
            _alertsQueries = alertsQueries;
        }

        public async Task<List<SupervisorAlert>> GenerateAlertsByCallCenters(int companyId, List<int> callCenterIds)
        {
            var result = new List<SupervisorAlert>();
            if (!IsAlertEnabled(companyId))
            {
                return result;
            }

            var notificationFrequency = NotificationFrequency(companyId);
            var minNotificationTriggerEventDuration = MinDurationOfEvent(companyId);

            foreach (var callCenterId in callCenterIds)
            {
                var lastAlertByCallCenter = await _alertsQueries.GetAlertLastTriggerTimeByCallCenter(companyId, _alertType, callCenterId);

                var timeWhenAlertCanBeTriggered = lastAlertByCallCenter + notificationFrequency;

                if (timeWhenAlertCanBeTriggered > DateTime.UtcNow)
                {
                    continue;
                }

                var notificationAlert = await GenerateAlertForCallCenter(companyId, minNotificationTriggerEventDuration, callCenterId);

                if (notificationAlert != null)
                {
                    result.Add(notificationAlert);
                }
            }
            return result;
        }


        protected abstract Task<SupervisorAlert> GenerateAlertForCallCenter(int companyId, int minDurationInMinutes, int callCenterId);
        protected abstract bool IsAlertEnabled(int companyId);
        protected abstract TimeSpan NotificationFrequency(int companyId);
        protected abstract int MinDurationOfEvent(int companyId);
    }
}
