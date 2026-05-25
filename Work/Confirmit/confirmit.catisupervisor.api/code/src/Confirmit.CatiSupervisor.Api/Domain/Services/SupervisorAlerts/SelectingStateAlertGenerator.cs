using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public class SelectingStateAlertGenerator : InterviewerStateRelatedAlertGenerator
    {
        private ITaskQueries _taskQueries { get; set; }

        public SelectingStateAlertGenerator(
            AlertingSettingsProvider alertingSettingsProvider,
            IAlertQueries alertsQueries,
            ITaskQueries taskQueries) : base(alertsQueries)
        {
            _taskQueries = taskQueries;
            _alertingSettingsProvider = alertingSettingsProvider;
            _alertType = AlertType.Selecting;
            _notificationSubject = "Interviewer(s) in Selecting state";
            _notificationTextSingle = "Selecting: The following interviewer has been in the selecting state for an extended period: {0}";
            _notificationTextPlural = "Selecting: The following {0} interviewers have been in the selecting state for an extended period: {1}{2}";
        }

        protected override string[] ExcludedGroupNames(int companyId)
        {
            return _alertingSettingsProvider.SelectingStateExcludedInterviewerGroups(companyId);
        }

        protected override async Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId)
        {
            return await _taskQueries.GetInterviewersInSpecificState(companyId, minDurationInMinutes, callCenterId, InterviewState.SELECTING);
        }

        protected override bool IsAlertEnabled(int companyId)
        {
            return _alertingSettingsProvider.IsSelectingStateAlertEnabled(companyId);
        }

        protected override int MinDurationOfEvent(int companyId)
        {
            return _alertingSettingsProvider.MinDurationOfSelectingStateInMinutes(companyId);
        }

        protected override int MinNumberOfInterviewersInSpecificState(int companyId)
        {
            return _alertingSettingsProvider.MinNumberOfInterviewersInSelectingState(companyId);
        }

        protected override TimeSpan NotificationFrequency(int companyId)
        {
            return _alertingSettingsProvider.SelectingStateNotificationFrequency(companyId);
        }
    }
}
