using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class TaskChoiceModeExtensions
    {
        public static TaskChoicePermissions CovertToTaskChoicePermissions(this TaskChoiceMode taskChoice)
        {
            switch (taskChoice)
            {
                case TaskChoiceMode.Automatic:
                    return TaskChoicePermissions.Automatic;
                case TaskChoiceMode.Manual:
                    return TaskChoicePermissions.Manual;
                case TaskChoiceMode.SurveyAssignment:
                    return TaskChoicePermissions.SurveyAssignment;
                default:
                    return TaskChoicePermissions.Automatic;
            }
        }
    }
}
