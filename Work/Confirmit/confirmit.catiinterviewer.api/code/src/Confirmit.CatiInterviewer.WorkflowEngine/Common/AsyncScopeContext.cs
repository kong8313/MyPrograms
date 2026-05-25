using System;
using System.Threading;
using Confirmit.NetCore.Common;
using Microsoft.Extensions.Configuration;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public class AsyncScopeContext: IConfirmitScopeContext
    {
        private readonly IConfiguration _configuration;
        private static readonly AsyncLocal<string> AsyncCorrelationId = new AsyncLocal<string>();
        private static readonly AsyncLocal<string> AsyncInitiatingService = new AsyncLocal<string>();
        private static readonly AsyncLocal<string> AsyncReferrerService = new AsyncLocal<string>();

        public AsyncScopeContext(IConfiguration configuration) => _configuration = configuration;

        public string CorrelationId
        {
            get => AsyncCorrelationId.Value ?? Guid.NewGuid().ToString("N");
            set => AsyncCorrelationId.Value = value;
        }

        public string InitiatingService
        {
            get => AsyncInitiatingService.Value ?? ReferrerService;
            set => AsyncInitiatingService.Value = value;
        }

        public string ReferrerService
        {
            get => AsyncReferrerService.Value ?? ApplicationName;
            set => AsyncReferrerService.Value = value;
        }

        public string ApplicationName => _configuration.GetValue<string>("Confirmit:ApplicationName");
        
        public bool CorrelationIdExists => !string.IsNullOrEmpty(AsyncCorrelationId.Value);
    }
}