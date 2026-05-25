using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Common.Enums
{
    public enum DialType
    {
        Landline = 0,//We can use automatic dialing for interviews with such dial type
        Cellphone = 1,//We can't use automatic dial
        Assisted = 2//equates to Manual Dialing for cellphones using Agent-Assistance
    }
}
