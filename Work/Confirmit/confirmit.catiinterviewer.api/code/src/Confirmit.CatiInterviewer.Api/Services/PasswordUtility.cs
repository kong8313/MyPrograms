using System;
using System.Security.Cryptography;
using System.Text;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class PasswordUtility
    {
        public static string GenerateSaltValue()
        {
            var saltBytes = new byte[64];
            using (var rgn = new RNGCryptoServiceProvider())
            {
                rgn.GetBytes(saltBytes);
                return Convert.ToBase64String(saltBytes);
            }
        }

        public static string ComputePasswordHash(string password, string salt)
        {
            var value = password + salt;
            using (var hashFunction = new SHA512Managed())
            {
                var hash = hashFunction.ComputeHash(Encoding.Unicode.GetBytes(value));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
