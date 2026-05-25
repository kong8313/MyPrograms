using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients
{
    public interface INotifications
    {
        [Put("/notifications/schedule")]
        Task<HttpResponseMessage> ScheduleAsync(NotificationData data);

        [Put("/notifications/liveMonitoring")]
        Task<HttpResponseMessage> UpdateLiveMonitoringStatusAsync(UpdateLiveMonitoringStateNotificationData data);

        [Put("/notifications/dialerevents/calldroppedbyrespondent")]
        Task<HttpResponseMessage> CallDroppedByRespondentAsync(CallDroppedByRespondentNotificationData data);
    }
}