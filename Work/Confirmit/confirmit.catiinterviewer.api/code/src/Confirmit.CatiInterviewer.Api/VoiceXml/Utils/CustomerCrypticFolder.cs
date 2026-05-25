using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Confirmit.CatiInterviewer.Api.VoiceXml.Utils
{
    /// <summary>
    /// The SecretKey below is borrowed from 
    /// CompanyManager.GetCrypticFolderForCustomer() method [.\Confirmit.NET\Core\Firmglobal.Confirmit.Core\UserManagement\CompanyManager.cs]
    /// 
    /// Note, that the code will work correctly until something is changed in the corresponding authoring code.
    /// </summary>
    public class CustomerCrypticFolder : ICustomerCrypticFolder
    {
        private const string SecretKey = "secretkey";

        public string GetName(int companyId)
        {
            return ObsoleteHashUsedForFileLibraryFolderName(SecretKey + companyId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// The code is borrowed from 
        /// CryptoManager.CreateMD5Hash() method [.\Confirmit.NET\Framework\Firmglobal.Confirmit.Core.Common\CryptoManager.cs]
        /// We should never use MD5 for purposes other than supporting non-changeable legacy usages.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private string ObsoleteHashUsedForFileLibraryFolderName(string input)
        {
            var byteString = Encoding.UTF8.GetBytes(input);
            var byteHash = new MD5CryptoServiceProvider().ComputeHash(byteString);

            var result = new StringBuilder();

            foreach (var b in byteHash)
            {
                var c = b & 0x0f; // Lower bits 
                result.Append((char)(c + 65));
                c = b & 0xf0; // Higher bits 
                result.Append((char)((c % 25) + 65));
            }

            return result.ToString();
        }
    }
}