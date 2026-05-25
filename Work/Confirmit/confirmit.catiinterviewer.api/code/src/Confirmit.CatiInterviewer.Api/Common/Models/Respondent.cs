using System.Collections.Generic;

namespace Confirmit.CatiInterviewer.Api.Common.Models
{
    public class Respondent
    {
        public int Id { get; set; }
        public Dictionary<string, object> Values { get; set; }
        public Dictionary<string, string> Links { get; set; }
    }
}
