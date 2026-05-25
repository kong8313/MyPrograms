using Confirmit.NetCore.Cati.Framework.Common;
using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{   
    public class Call
    {
        //TODO: Add ShiftType and CallAssignment
        public CallState State { get; set; }
        public DateTime? TimeToCall { get; set; }
        public DateTime? TimeToExpire { get; set; }
        public int Priority { get; set; }
    }
}