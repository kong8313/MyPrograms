using System;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class RespondentTimezoneInfo
    {
        public int Id { get; set; }
        public TimeSpan Bias { get; set; }
        public string Name { get; set; }
    }
}
