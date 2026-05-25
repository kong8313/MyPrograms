using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Common.Models
{
    public class InterviewList
    {
        public List<string> Columns { get; set; }
        public List<Dictionary<string, object>> InterviewsData { get; set; }
    }
}
