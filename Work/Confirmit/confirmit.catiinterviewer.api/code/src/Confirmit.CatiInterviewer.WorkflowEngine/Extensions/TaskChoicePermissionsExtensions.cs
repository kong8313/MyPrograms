using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class TaskChoicePermissionsExtetnsions
    {
        public static int Count(this TaskChoicePermissions taskChoicePermissions)
        {
            return taskChoicePermissions.GetFlags().Count();
        }
        public static TaskChoiceMode GetFirstAllowed(this TaskChoicePermissions taskChoicePermissions)
        {
            if (taskChoicePermissions.HasFlag(TaskChoicePermissions.Automatic))
            {
                return TaskChoiceMode.Automatic;
            }
            if (taskChoicePermissions.HasFlag(TaskChoicePermissions.Manual))
            {
                return TaskChoiceMode.Manual;
            }
            if (taskChoicePermissions.HasFlag(TaskChoicePermissions.SurveyAssignment))
            {
                return TaskChoiceMode.SurveyAssignment;
            }
            return TaskChoiceMode.Automatic;
        }
        public static IEnumerable<TaskChoicePermissions> GetFlags(this TaskChoicePermissions taskChoicePermissions)
        {
            return Enum.GetValues(taskChoicePermissions.GetType()).Cast<TaskChoicePermissions>().Where(taskChoice => taskChoicePermissions.HasFlag(taskChoice));
        }
    }
}