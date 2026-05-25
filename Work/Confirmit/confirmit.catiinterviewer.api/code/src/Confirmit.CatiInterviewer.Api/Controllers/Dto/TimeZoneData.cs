using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class TimeZoneData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Bias { get; set; }
    }
}
