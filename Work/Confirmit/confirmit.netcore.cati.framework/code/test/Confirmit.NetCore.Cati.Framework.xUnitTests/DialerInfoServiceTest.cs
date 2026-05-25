using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs;
using DialerCommon;
using Xunit;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests
{
    public class DialerInfoServiceTest
    {
        [Fact]
        public async Task GetSupportedFeatures_OverrideValue_Success()
        {
            (DialerInfoService service, DialerInfoRepositoryStub repositoryStub) = GetDialerInfoService();

            var dialerId = 1;
            var features = new DialerFeatures();

            repositoryStub.AddSupportedFeatures(dialerId, new DialerFeatures());

            features.IsSoftphoneSingleSignOnSupported = true;
            repositoryStub.OverrideFeature(1, "IsSoftphoneSingleSignOnSupported", true);

            var dialerFeatures = await service.GetSupportedFeatures(1, dialerId);
            Assert.NotNull(dialerFeatures);

            Assert.True(DialerFeaturesEqual(features, dialerFeatures));
        }

        public bool DialerFeaturesEqual(DialerFeatures expected, DialerFeatures actual)
        {
            return expected.IsIVRSupported == actual.IsIVRSupported &&
            expected.IsInboundSupported == actual.IsInboundSupported &&
            expected.IsExternalTransferSupported == actual.IsExternalTransferSupported &&
            expected.IsInternalTransferSupported == actual.IsInternalTransferSupported &&
            expected.IsCoachingSupported == actual.IsCoachingSupported &&
            expected.IsBargingSupported == actual.IsBargingSupported &&
            expected.IsMonitoringMuteSupported == actual.IsMonitoringMuteSupported &&
            expected.IsSoftphoneSingleSignOnSupported == actual.IsSoftphoneSingleSignOnSupported &&
            expected.IsAudioContentDownloadSupported == actual.IsAudioContentDownloadSupported &&
            expected.CustomIvrPipeline == actual.CustomIvrPipeline;
        }
        
        private (DialerInfoService, DialerInfoRepositoryStub) GetDialerInfoService()
        {
            var dialerInfoRepositoryStub = new DialerInfoRepositoryStub();
            return (new DialerInfoService(dialerInfoRepositoryStub), dialerInfoRepositoryStub);
        }
    }
}
