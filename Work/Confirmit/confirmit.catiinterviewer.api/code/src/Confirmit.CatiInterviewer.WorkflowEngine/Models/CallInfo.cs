using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class CallInfo
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public DateTime? TimeInShift { get; set; }
        public DateTime? TimeToExpire { get; set; }
        public int Priority { get; set; }
        public int AppointmentId { get; set; }
        public CallExplicitType ResourceType { get; set; }
        public Guid RuleNumber { get; set; }
        public int OldPriority { get; set; }
        public int ConditionValue { get; set; }
        public int CellId { get; set; }
        public DialType DialType { get; set; }
        public CallTypes Type { get; set; }
        public int DialerId { get; set; }
        public long ActiveDialId { get; set; }
        public CallState CallState { get; set; }
        public int ShiftId { get; set; }
        public int Resource { get; set; }
    }
}