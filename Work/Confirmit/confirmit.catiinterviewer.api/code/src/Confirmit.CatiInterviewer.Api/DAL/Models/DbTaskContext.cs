using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class DbTaskContext
    {
        public DbTaskContext()
        {
            DialHistories = new List<TaskDialHistory>();
        }

        public List<TaskDialHistory> DialHistories { get; set; }

        public TransferOptions TransferOptions { get; set; }

        public long? ActiveDialId { get; set; }

        public string TransferId { get; set; }
        
        public DateTime? ActiveDialStart { get; set; }

        public string ActiveDialDialerCallerId { get; set; }
        public string ActiveDialTelephoneNumber { get; set; }
        public int? ActiveDialRingTime { get; set; }
        public CallOutcome? ActiveDialCallOutcome { get; set; }
        public Dictionary<string, string> ActiveDialCallOutcomeMetadata { get; set; }
        
        public bool? IsLiveMonitoringEnabled { get; set; }
    }

    public class TaskDialHistory
    {
        public long DialId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
        public string DialerCallerId { get; set; }
        public string TelephoneNumber { get; set; }
        public int? RingTime { get; set; }
        public CallOutcome? DialerCallOutcome { get; set; }
        public Dictionary<string, string> CallOutcomeMetadata { get; set; }
    }
}