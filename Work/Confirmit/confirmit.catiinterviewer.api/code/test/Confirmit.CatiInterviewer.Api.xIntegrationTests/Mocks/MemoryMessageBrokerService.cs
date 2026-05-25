using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Events;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Mocks;

class MemoryMessageBrokerService : IMessageBrokerService
{
    public Task PublishAllMessages()
    {
        throw new NotImplementedException();
    }

    public void SendAudioMonitoringStatusChangedToSupervisor(int companyId, int interviewerId)
    {
        throw new NotImplementedException();
    }

    public void SendSqlTableUpdatedNotification(int companyId, string tableName)
    {
        throw new NotImplementedException();
    }

    public void SendChatCreatedNotificationToSupervisors(int companyId, int callCenterId)
    {
        throw new NotImplementedException();
    }

    public void SendConsoleStateChangedNotification(int companyId, int personId, string messageBrokerRoutingKey, ConsoleData consoleData = null)
    {
        throw new NotImplementedException();
    }

    public void SendHeartbeatNotification()
    {
        throw new NotImplementedException();
    }

    public void SendInterviewerNewMessageNotification(int companyId, int personId, int chatId, string messageBrokerRoutingKey)
    {
        throw new NotImplementedException();
    }

    public void SendLiveMonitoringEvents(int companyId, long monitoringSessionId, IEnumerable<MonitoringEvent> events)
    {
        throw new NotImplementedException();
    }

    public void SendSupervisorNewMessageNotification(int companyId, int chatId, IEnumerable<string> subscribedSupervisors)
    {
        throw new NotImplementedException();
    }
}