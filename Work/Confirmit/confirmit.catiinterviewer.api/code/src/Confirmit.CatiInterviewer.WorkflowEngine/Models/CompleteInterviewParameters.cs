using System;
using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class CompleteInterviewParameters
    {
        public CompleteInterviewOperationType OperationType { get; set; }
        public int ITS { get; set; }
        public int? LastCallPersonId { get; set; }
        public string CliNumber { get; set; }
        public string DdiNumber { get; set; }

        public int CallCenterId { get; set; }

        public DateTime? CallDeliveryTime { get; set; }

        public TimeSpan WaitingTime { get; set; }
        public TimeSpan InterviewingTime { get; set; }
        public TimeSpan OpenEndReviewingTime { get; set; }
        public TimeSpan ConnectedTime { get; set; }
        public TimeSpan WrapTime { get; set; }
        public TimeSpan PreviewTime { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
        public List<DialHistory> DialHistories { get; set; }
        public int? CallAttemptNumber { get; set; }
    }
}