using System;

namespace Confirmit.CatiInterviewer.Api.Common.Exceptions
{
    public class DesktopConsoleConflictException : Exception
    {
        public DesktopConsoleConflictException(): base("Can not apply BBCC events on desktop console state.")
        {

        }
    }
}
