using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class NewOneWayMessageNotificationData : NotificationData
    {
        public string Message { get; set; }
        public string SupervisorName { get; set; }
        public int[] Ids { get; set; }
    }
}
