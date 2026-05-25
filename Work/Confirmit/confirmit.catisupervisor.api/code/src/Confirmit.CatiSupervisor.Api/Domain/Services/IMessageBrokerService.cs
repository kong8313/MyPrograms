using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface IMessageBrokerService
    {
        Task SendChatChangedNotificationToSupervisors(int companyId, int chatId, List<string> subscribedSupervisors);
        Task SendAllChatsChangedNotificationToSupervisors(int companyId, int callCenterId);
        Task SendChatCreatedNotificationToSupervisors(int companyId, int callCenterId);
        Task SendChatChangedNotificationToInterviewer(int companyId, int personId, int chatId, string message, string senderName, DateTime chatCreationDate, ChatCreatorType chatCreatorType);
    }
}
