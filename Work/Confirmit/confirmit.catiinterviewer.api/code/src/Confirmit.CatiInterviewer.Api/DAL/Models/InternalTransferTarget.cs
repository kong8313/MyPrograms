using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class InternalTransferTarget
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CountOfTotalInterviewersLoggedIn { get; set; }
        public int CountOfFreeInterviewersLoggedIn { get; set; }
    }
}
