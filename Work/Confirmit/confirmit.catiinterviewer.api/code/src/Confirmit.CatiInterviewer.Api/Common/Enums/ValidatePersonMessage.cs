using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Common.Enums
{
    public enum ValidatePersonMessage
    {
        Success,
        Unauthorized,
        PasswordExpired,
        ExceededMaximumCatiInterviewersCount,
        PasswordNeedsChange
    }
}
