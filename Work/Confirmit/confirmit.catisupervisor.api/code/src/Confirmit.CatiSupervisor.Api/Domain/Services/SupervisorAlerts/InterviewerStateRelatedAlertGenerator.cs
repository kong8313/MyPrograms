using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.Notification.Sdk.V1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public abstract class InterviewerStateRelatedAlertGenerator : AbstractAlertGenerator
    {
        protected string _notificationSubject;
        protected string _notificationTextPlural;
        protected string _notificationTextSingle;

        public InterviewerStateRelatedAlertGenerator(
            IAlertQueries alertsQueries) : base(alertsQueries)
        {
        }

        protected override async Task<SupervisorAlert> GenerateAlertForCallCenter(int companyId, int minDurationInMinutes, int callCenterId)
        {
            var minimumNumberOfInterviewersInNeededState = MinNumberOfInterviewersInSpecificState(companyId);
            var excludedGroupdNames = ExcludedGroupNames(companyId);

            var interviewersInNeededState = await GetInterviewersInSpecificState(companyId, minDurationInMinutes, callCenterId);
            var interviewersWithAllowedGroups = interviewersInNeededState.Where(
                x => !x.GroupNames.Any(
                    groupName => excludedGroupdNames.Any(
                        excluded => excluded.Equals(groupName, StringComparison.OrdinalIgnoreCase)
                        )
                    )
                ).ToArray();

            if (minimumNumberOfInterviewersInNeededState > interviewersWithAllowedGroups.Length)
            {
                return null;
            }

            var messageText = GetNotificationText(interviewersWithAllowedGroups);

            return new SupervisorAlert()
            {
                MarkdownMessage = messageText,
                Subject = _notificationSubject,
                Topic = "Supervisor alert",
                Importance = MessageImportance.High,
                AlertType = _alertType,
                CallCenterId = callCenterId,
            };
        }

        protected abstract Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId);
        
        protected abstract string[] ExcludedGroupNames(int companyId);
        
        protected abstract int MinNumberOfInterviewersInSpecificState(int companyId);
        
        protected string GetNotificationText(InterviewerWithGroups[] interviewers) 
        {
            if (interviewers.Length == 1)
            {
                return string.Format(_notificationTextSingle, interviewers.First().Name);
            }
            else
            {
                var maxInterviewersToDisplay = 20;
                var interviewerNames = string.Join(", ", interviewers.Take(maxInterviewersToDisplay).Select(x => x.Name));
                return string.Format(_notificationTextPlural, interviewers.Length, interviewerNames, interviewers.Length > maxInterviewersToDisplay ? "..." : "");
            } 
        }
    }
}
