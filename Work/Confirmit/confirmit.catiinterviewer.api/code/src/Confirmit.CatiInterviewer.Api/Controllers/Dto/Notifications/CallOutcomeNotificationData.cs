using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications
{

    public class CallOutcomeNotificationData : NotificationData
    {
        public int DialerId { get; set; }
        public string TenantId { get; set; }
        public long CampaignId { get; set; }
        public int PersonId { get; set; }
        public string ContactId { get; set; }
        public long CallId { get; set; }
        public CallOutcome CallOutcome { get; set; }
        public string DialerCallerId { get; set; }
        public int RingTime { get; set; }
        public Dictionary<string, string> CallOutcomeMetadata { get; set; }
    }
}