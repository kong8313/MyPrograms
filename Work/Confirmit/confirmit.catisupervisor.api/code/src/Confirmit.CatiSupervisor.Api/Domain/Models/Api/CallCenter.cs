using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class CallCenter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public bool CanBeDeleted { get; set; }
        public int LocalTimezoneId { get; set; }
        public int DialerId { get; set; }
        public int[] DialerIds { get; set; }
        public bool HidePii { get; set; }
        public int TimeZoneUtcBiasMinutes { get; set; }

    }
    
    public class NewCallCenterModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int LocalTimezoneId { get; set; }
        public int DialerId { get; set; }
        public bool HidePii { get; set; }
    }
}
