using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class ExtendedCall
    {
        public int callid { get; set; }
        public int ApptID { get; set; }
        public int SurveySID { get; set; }
        public int iid { get; set; }
        public CallState CallState { get; set; }
        public int ShiftID { get; set; }
        public int Priority { get; set; }
        public DateTime? TimeInShift { get; set; }
        public DateTime? TimeToExpire { get; set; }
        public int Resource { get; set; }
        public CallExplicitType Resource_Type { get; set; }
        public int OldPriority { get; set; }
        public Guid RuleNumber { get; set; }
        public int ConditionValue { get; set; }
        public int CellId { get; set; }
        public DialType DialTypeId { get; set; }
        public CallTypes Type { get; set; }
        public int DialerId { get; set; }
        public long ActiveDialId { get; set; }
    }
}
