using Confirmit.Security.Crypto.Web.NetStandard;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Encryption
{
    public class MachineKeyEncryptor : IMachineKeyEncryptor
    {
        private readonly StateBagEncryptor _encryptor;

        public MachineKeyEncryptor(IOptions<MachineKeyConfig> config)
        {
            if (config is null)
                throw new ArgumentNullException(nameof(config));

            _encryptor = new StateBagEncryptor(config.Value.ValidationKey, config.Value.DecryptionKey);
        }

        public string Encrypt(DataProtection dataProtection, byte[] data)
        {
            return _encryptor.Encrypt(dataProtection, data);
        }
    }
}
