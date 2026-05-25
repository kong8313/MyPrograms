using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Events;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IMessageBrokerService
    {
        void SendConsoleStateChangedNotification(int companyId, int personId, string messageBrokerRoutingKey, ConsoleData consoleData = null);
        void SendInterviewerNewMessageNotification(int companyId, int personId, int chatId, string messageBrokerRoutingKey);
        void SendSupervisorNewMessageNotification(int companyId, int chatId, IEnumerable<string> subscribedSupervisors);
        void SendChatCreatedNotificationToSupervisors(int companyId, int callCenterId);
        void SendHeartbeatNotification();
        Task PublishAllMessages();
        void SendLiveMonitoringEvents(int companyId, long monitoringSessionId, IEnumerable<MonitoringEvent> events);
        void SendAudioMonitoringStatusChangedToSupervisor(int companyId, int interviewerId);
        void SendSqlTableUpdatedNotification(int companyId, string tableName);
    }
}
