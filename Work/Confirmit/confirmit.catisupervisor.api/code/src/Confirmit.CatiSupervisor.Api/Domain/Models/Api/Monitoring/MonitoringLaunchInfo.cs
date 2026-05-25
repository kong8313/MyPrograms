using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    [Serializable]
    public class MonitoringLaunchInfo
    {
        public int CompanyId { get; set; }
        public string ServerName { get; set; }
        public string EncryptedData { get; set; }
        public bool PreventSeparateInstance { get; set; }
    }
}
