using Confirmit.Security.Crypto.Web.NetStandard;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Encryption
{
    public interface IMachineKeyEncryptor
    {
        public string Encrypt(DataProtection dataProtection, string data);
    }
}
