using Confirmit.Security.Crypto.Web.NetStandard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Encryption
{
    public interface IMachineKeyEncryptor
    {
        public string Encrypt(DataProtection dataProtection, byte[] data);
    }
}
