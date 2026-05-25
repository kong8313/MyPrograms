using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class TransferFinishNotificationData : NotificationData
    {
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string TransferId { get; set; }
    }
}
