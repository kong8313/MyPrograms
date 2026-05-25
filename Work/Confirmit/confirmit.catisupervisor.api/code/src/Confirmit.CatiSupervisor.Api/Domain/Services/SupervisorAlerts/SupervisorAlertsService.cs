using Confirmit.Notification.Sdk.V1.Abstract;
using Confirmit.Notification.Sdk;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Notification.Sdk.V1;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Microsoft.Extensions.Logging;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using System;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public class SupervisorAlertsService
    {
        private readonly IEnvelopeWriter _envelopeWriter;
        private readonly INotificationApiClient _notificationApiClient;
        private readonly UserQueries _userQueries;
        private readonly IAlertQueries _alertsQueries;
        private readonly List<IAlertGenerator> _alertGenerators;
        private readonly ILogger<SupervisorAlertsService> _logger;
        private readonly ITimezoneService _timezoneService;
        private readonly TimezoneQueries _timezoneQueries;
        private readonly ICallCentersProvider _callCentersProvider;

        public SupervisorAlertsService(
            IEnvelopeWriter envelopeWriter,
            INotificationApiClient notificationApiClient,
            UserQueries userQueries,
            IEnumerable<IAlertGenerator> alertGenerators,
            IAlertQueries alertsQueries,
            ILogger<SupervisorAlertsService> logger,
            ITimezoneService timezoneService,
            TimezoneQueries timezoneQueries,
            ICallCentersProvider callCentersProvider)
        {
            _envelopeWriter = envelopeWriter;
            _notificationApiClient = notificationApiClient;
            _userQueries = userQueries;
            _alertGenerators = alertGenerators.ToList();
            _alertsQueries = alertsQueries;
            _logger = logger;
            _timezoneService = timezoneService;
            _timezoneQueries = timezoneQueries;
            _callCentersProvider = callCentersProvider;
        }

        public async Task SendAlertsToSupervisors(int companyId, List<ActiveSupervisorInfo> activeSupervisors)
        {
            if (activeSupervisors.Count == 0)
            {
                return;
            }

            var userNamesWithIds = await _userQueries.GetUserIds(activeSupervisors.Select(x => x.UserName).ToList());
            var catiAdministrators = await _userQueries.GetUsersWithCATIAdministrate();
            var anyCatiAdminsLoggedIn = userNamesWithIds.Any(x => catiAdministrators.Contains(x.Value));
            
            var callCenters = await GetCallCentersDistinct(activeSupervisors, anyCatiAdminsLoggedIn, companyId);
            var callCenterIds = callCenters.Keys.ToList();
            var callCenterCount = (await _callCentersProvider.GetAll(companyId)).Count;
            var timestampByCallCenter = await GetTimeInCallCenterTimezone(companyId, callCenterIds);

            foreach (var alertGenerator in _alertGenerators)
            {
                var alertsByCallCenter = await alertGenerator.GenerateAlertsByCallCenters(companyId, callCenterIds);

                foreach (var alert in alertsByCallCenter)
                {
                    var callCenterName = callCenterCount > 1 ? $" (Call center: {callCenters[alert.CallCenterId]})" : "";
                    var envelope = _envelopeWriter
                        .PreferredChannel(Knowledge.Envelope.Channel.ChannelType.Inbox)
                        .MarkdownMessage($"[{timestampByCallCenter[alert.CallCenterId]}] {alert.MarkdownMessage}")
                        .Subject($"{alert.Subject}{callCenterName}")
                        .Importance(alert.Importance)
                        .Topic(alert.Topic);

                    var supervisorSentInOneCallCenter = new List<string>();
                    foreach (var supervisor in activeSupervisors)
                    {
                        var userId = userNamesWithIds[supervisor.UserName];
                        // Make sure we don't send more than one notification of each type to one user
                        if (supervisor.CallCenterId == alert.CallCenterId || catiAdministrators.Contains(userId))
                        {
                            envelope.To().ProfessionalUser(userId);
                            supervisorSentInOneCallCenter.Add(supervisor.UserName);
                        }
                    }
                    var envelopeSealed = envelope.Seal();
                    if (supervisorSentInOneCallCenter.Any())
                    {
                        await _alertsQueries.UpdateAlertLastTriggerTime(companyId, alert.AlertType, alert.CallCenterId);
                        await _notificationApiClient.Deliver(envelopeSealed);
                        _logger.LogInformation($"Sent \"{alert.Topic}: {alert.AlertType}\" notification to active users \"{string.Join(", ", supervisorSentInOneCallCenter)}\" with CallCenterId: \"{alert.CallCenterId}\".");
                    }
                    envelope.Clear().All();
                }
            }
        }

        private async Task<Dictionary<int, string>> GetCallCentersDistinct(List<ActiveSupervisorInfo> activeSupervisors, bool anyCatiAdminsLoggedIn, int companyId)
        {
            if (anyCatiAdminsLoggedIn)
            {
                return (await _callCentersProvider.GetAll(companyId))
                    .ToDictionary(x => x.Id, y => y.Name);
            } else
            {
                return activeSupervisors.GroupBy(x => x.CallCenterId)
                    .Select(x => x.First())
                    .ToDictionary(x => x.CallCenterId, y => y.CallCenterName);
            }
        }

        private async Task<Dictionary<int, string>> GetTimeInCallCenterTimezone(int companyId, List<int> callCenterIds)
        {
            var timestampByCallCenter = new Dictionary<int, string>();

            foreach (var callCenterId in callCenterIds)
            {
                var timezoneId = await _timezoneQueries.GetCallCenterTimezoneId(companyId, callCenterId);
                var timeInCallCenterTimezone = await _timezoneService.ConvertTimeFromUtc(companyId, timezoneId, DateTime.UtcNow);
                timestampByCallCenter.Add(callCenterId, timeInCallCenterTimezone.ToString("HH:mm:ss"));
            }

            return timestampByCallCenter;
        }
    }
}
