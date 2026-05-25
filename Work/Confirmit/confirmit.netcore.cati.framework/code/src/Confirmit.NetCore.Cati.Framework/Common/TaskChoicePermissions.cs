using System;

namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Represents interviewer task choice.
    /// Uses to specify several task choices allowed to interviewer.
    /// </summary>
    [Flags]
    public enum TaskChoicePermissions
    {
        Automatic = 1,
        Manual = 2,
        SurveyAssignment = 4
    }
}