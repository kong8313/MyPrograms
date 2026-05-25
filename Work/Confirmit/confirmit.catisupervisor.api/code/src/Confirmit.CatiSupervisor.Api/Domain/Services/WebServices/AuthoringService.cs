using System;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using AuthoringService;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Configuration.Bootstrap;
using Confirmit.NetCore.Identity.Sdk.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices
{
    public class AuthoringService : IAuthoringService
    {
        private readonly IHttpContextAccessor _context;
        private readonly FusionAuthoringSoapClient _service;
        private readonly IUserInfoProvider _user;
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly ILogger<AuthoringService> _logger;
        
        public AuthoringService(
            IHttpContextAccessor context,
            IUserInfoProvider user,
            SystemSettingsProvider systemSettingsProvider,
            IOptions<UrlSettingsProvider> urlSettings,
            ILogger<AuthoringService> logger)
        {
            _context = context;
            _user = user;
            _logger = logger;
            string url;
            if (!string.IsNullOrEmpty(urlSettings.Value.WebServiceAuthoring))
            {
                url = urlSettings.Value.WebServiceAuthoring;
            }
            else if (BootstrapConfig.IsContainerEnvironment)
            {
                url = "http://internal-soap-14-api/confirmit/internalwebservices/14.0/FusionAuthoring.asmx";
            }
            else
            {
                url = systemSettingsProvider.AuthoringWebServiceUrl;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            _service = new FusionAuthoringSoapClient(
                customBinding,
                new EndpointAddress(url));
            
            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3,
                    _ => TimeSpan.FromSeconds(1),
                    (exception, _, attempt) =>
                    {
                        _logger.LogWarning(exception, $"Attempt '{attempt}' to call AuthoringService failed.");
                    });
        }
        
        private static HttpBindingBase GetBinding<T>() where T : HttpBindingBase, new()
        {
            HttpBindingBase binding = new T {
                MaxReceivedMessageSize = 16777216,
                ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
            };

            return binding;
        }

        public async Task SendMail(string[] addressesTo, string addressBcc, string messageSubject, string messageBody,
            AttachmentCollection messageAttachments)
        {
            var attachment = messageAttachments.FirstOrDefault();
            byte[] attachmentByte = null;
            if (attachment != null)
            {
                attachmentByte = new BinaryReader(attachment.ContentStream).ReadBytes((int)attachment.ContentStream.Length);
            }

            var clientKey = GetSecurityKey();
            await _service.SendMailAsync(clientKey, _user.NativeCompanyId, addressesTo, addressBcc,
                messageSubject, messageBody, attachmentByte, attachment != null ? attachment.Name : "");
        }

        public async Task UpdateQuotaList(string projectId, string quotaName, QuotaList quotaList)
        {
            var clientKey = GetSecurityKey();
            await _retryPolicy.ExecuteAsync(() => _service.UpdateQuotaListAsync(clientKey, projectId, quotaName, quotaList, DatabaseType.Production)).ConfigureAwait(false);
        }

        public async Task SynchronizeQuota(string projectId, string quotaName)
        {
            var clientKey = GetSecurityKey();
            await _retryPolicy.ExecuteAsync(() => _service.SynchronizeQuotaAsync(clientKey, projectId, quotaName, DatabaseType.Production)).ConfigureAwait(false);
        }

        public async Task<QuotaList> GetQuotaList(string projectId, string quotaName)
        {
            var clientKey = GetSecurityKey();
            return await _retryPolicy.ExecuteAsync(() => _service.GetQuotaListAsync(clientKey, projectId, quotaName, QuotaMode.DesignWithProductionCounter)).ConfigureAwait(false);
        }

        private string GetSecurityKey()
        {
            return _context.HttpContext.User.GetClaim<string>("SecurityKey");
        }
    }
}