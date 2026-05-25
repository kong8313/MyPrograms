using Confirmit.CatiInterviewer.WorkflowEngine.Events;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications
{
    public class AgentStateNotificationData : NotificationData
    {
        public int DialerId { get; set; }
        public string TenantId { get; set; }
        public long CampaignId { get; set; }
        public int PersonId { get; set; }
        public AgentState AgentState { get; set; }
    }
}