using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Confirmit.Security.Crypto;

namespace SurveysCleaner.Refit
{
    public class AuthenticatedHttpClientHandler : HttpClientHandler
    {
        private readonly string _token;
        private readonly int? _companyId;

        public AuthenticatedHttpClientHandler(string token, int? companyId)
        {
            _token = token ?? throw new ArgumentNullException();
            _companyId = companyId;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            if (_companyId != null)
            {
                var stringEncryption = new StringEncryption(
                    ConfirmitConfiguration.GetStringValue(
                        "Aes128Key",
                        string.Empty));
                request.Headers.Add("caticompany", new List<string> { stringEncryption.EncryptString(_companyId.ToString()) });
            }

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
