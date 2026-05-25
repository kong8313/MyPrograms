using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Encryption
{
    public class MachineKeyConfig
    {
        public string Validation { get; set; }
        public string ValidationKey { get; set; }
        public string DecryptionKey { get; set; }
    }
}
