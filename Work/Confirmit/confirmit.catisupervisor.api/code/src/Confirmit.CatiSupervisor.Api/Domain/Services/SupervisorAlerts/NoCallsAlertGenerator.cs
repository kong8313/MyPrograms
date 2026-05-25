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
    public class NoCallsAlertGenerator : InterviewerStateRelatedAlertGenerator
    {
        private ITaskQueries _taskQueries { get; set; }
        public NoCallsAlertGenerator(
            AlertingSettingsProvider alertingSettingsProvider,
            IAlertQueries alertsQueries,
            ITaskQueries taskQueries) : base(alertsQueries)
        {
            _taskQueries = taskQueries;
            _alertingSettingsProvider = alertingSettingsProvider;
            _alertType = AlertType.NoCalls;
            _notificationSubject = "Interviewer(s) in No Calls state";
            _notificationTextSingle = "No Calls: The following interviewer is currently not receiving calls: {0}";
            _notificationTextPlural = "No Calls: The following {0} interviewers are currently not receiving calls: {1}{2}";
        }

        protected override string[] ExcludedGroupNames(int companyId)
        {
            return _alertingSettingsProvider.NoCallsExcludedInterviewerGroups(companyId);
        }

        protected override async Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId)
        {
            return await _taskQueries.GetInterviewersInSpecificState(companyId, minDurationInMinutes, callCenterId, InterviewState.NO_CALLS);
        }

        protected override bool IsAlertEnabled(int companyId)
        {
            return _alertingSettingsProvider.IsNoCallsAlertEnabled(companyId);
        }

        protected override int MinDurationOfEvent(int companyId)
        {
            return _alertingSettingsProvider.MinDurationOfNoCallsStateInMinutes(companyId);
        }

        protected override int MinNumberOfInterviewersInSpecificState(int companyId)
        {
            return _alertingSettingsProvider.MinNumberOfInterviewersInNoCallsState(companyId);
        }

        protected override TimeSpan NotificationFrequency(int companyId)
        {
            return _alertingSettingsProvider.NoCallsNotificationFrequency(companyId);
        }
    }
}
