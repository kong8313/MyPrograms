using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class UpdateUnreadMesssageCountData
    {
        public int CompanyId { get; set; }
        public int PersonId { get; set; }
    }
}
