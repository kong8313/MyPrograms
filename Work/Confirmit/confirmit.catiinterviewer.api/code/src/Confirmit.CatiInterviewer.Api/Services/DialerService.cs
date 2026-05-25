using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class DialerService: IDialerService
    {
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly WebServiceRetryCaller _retryCaller;
        private readonly IMemoryCache _dialersCached;
        private readonly IDialerQueries _dialerQueries;
        private readonly DialerInfoService _dialerInfoService;
        public DialerService(IMultimodeServiceFactory multimodeServiceFactory, WebServiceRetryCaller retryCaller, IMemoryCache dialersCached, IDialerQueries dialerQueries, DialerInfoService dialerInfoService)
        {
            _multimodeServiceFactory = multimodeServiceFactory;
            _retryCaller = retryCaller;
            _dialersCached = dialersCached;
            _dialerQueries = dialerQueries;
            _dialerInfoService = dialerInfoService;
        }

        public async Task<bool> DoesDialerSupportSoftphoneIntegration(int companyId, int dialerId)
        {
            var features = await _dialerInfoService.GetSupportedFeatures(companyId, dialerId);
            return features.IsSoftphoneSingleSignOnSupported ?? false;
        }
        
        public async Task<bool> DoesDialerSupportCustomIvrPipeline(int companyId, int dialerId)
        {
            var features = await _dialerInfoService.GetSupportedFeatures(companyId, dialerId);
            return features.CustomIvrPipeline ?? false;
        }

        public async Task<bool> IsDialerInitializedAndAvailable(int companyId, int dialerId)
        {
            var dialer = await GetDialerByIdAsync(companyId, dialerId);
            return dialer.IsActive && dialer.DialerOperationalStateNotification;
        }

        public Task<DialerInfo> GetDialerByIdAsync(int companyId, int dialerId)
        {
            return _dialersCached.GetOrCreate($"Dialers.{companyId}.{dialerId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                return await _dialerQueries.GetAsync(companyId, dialerId);
            });
        }
    }
}
