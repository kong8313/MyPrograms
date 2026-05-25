using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class PersonInfo
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public TaskChoiceMode TaskChoice { get; set; }
        public DialType DialType { get; set; }
        public int CallCenterId { get; set; }
        public AgentType AgentType { get; set; }
        public TaskChoicePermissions TaskChoicePermissions { get; set; }
        public int? AutomaticSurveyId { get; set; }
        public AssignmentListMode AssignmentsListMode { get; set; }
        public string Location { get; set; }
        public bool ImproperLogout { get; set; }
        public bool IsSSOEnabled { get; set; }
        // If True password might be needed to be changed by user
        public bool PasswordNeedsChange { get; set; }
        public TaskChoiceMode TaskChoiceOriginal { get; set; }
        public TaskChoicePermissions TaskChoicePermissionsOriginal { get; set; }
        public bool IsIvrAgent()
        {
            return AgentType == AgentType.IvrAgent;
        }
    }
}