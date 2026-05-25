using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class TaskChoiceSettings
    {
        public TaskChoiceMode TaskChoice { get; set; }
        public SurveyInfo Survey { get; set; }

        public TaskChoiceSettings() { }
        public TaskChoiceSettings(TaskChoiceMode taskChoice, SurveyInfo survey)
        {
            TaskChoice = taskChoice;
            Survey = survey;
        }
    }

}
