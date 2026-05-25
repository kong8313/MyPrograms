using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public class WaitingStateAlertGenerator : InterviewerStateRelatedAlertGenerator
    {
        private ITaskQueries _taskQueries { get; set; }

        public WaitingStateAlertGenerator(
            AlertingSettingsProvider alertingSettingsProvider,
            IAlertQueries alertsQueries,
            ITaskQueries taskQueries) : base(alertsQueries)
        {
            _alertingSettingsProvider = alertingSettingsProvider;
            _taskQueries = taskQueries;
            _alertType = AlertType.Waiting;
            _notificationSubject = "Interviewer(s) in Waiting state";
            _notificationTextPlural = "Waiting: The following {0} interviewers are currently not receiving connected calls: {1}{2}";
            _notificationTextSingle = "Waiting: The following interviewer is currently not receiving connected calls: {0}";
        }

        protected override string[] ExcludedGroupNames(int companyId)
        {
            return _alertingSettingsProvider.WaitingStateExcludedInterviewerGroups(companyId);
        }

        protected override async Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId)
        {
            return await _taskQueries.GetInterviewersInWaitingCallState(companyId, minDurationInMinutes, callCenterId);
        }

        protected override bool IsAlertEnabled(int companyId)
        {
            return _alertingSettingsProvider.IsWaitingStateAlertEnabled(companyId);
        }

        protected override int MinDurationOfEvent(int companyId)
        {
            return _alertingSettingsProvider.MinDurationOfWaitingStateInMinutes(companyId);
        }

        protected override int MinNumberOfInterviewersInSpecificState(int companyId)
        {
            return _alertingSettingsProvider.MinNumberOfInterviewersInWaitingState(companyId);
        }

        protected override TimeSpan NotificationFrequency(int companyId)
        {
            return _alertingSettingsProvider.WaitingStateNotificationFrequency(companyId);
        }
    }
}
