using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    [Collection(TestCollections.DialerSpecificTests)]
    public class DialersTests : IntegrationTestBase<DialersFixture>, IClassFixture<DialersFixture>
    {
        public DialersTests(ITestOutputHelper outputHelper, DialersFixture fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task AddNewDialer_GetCreatedDialer_UpdateCreatedDialer_DeleteCreatedDialer_CheckDialerDelete()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var oldDialerCount = (await Fixture.DialersService.GetAllDialers()).Count();
                //Add new dialer
                var dialer = Fixture.CreateNewDialerData();
                var result = await Fixture.DialersService.AddDialer(dialer);
                Assert.True(result.IsSuccessStatusCode);

                // Get created dialer and assert properties
                var createdDialer = await Fixture.DialersService.GetDialer(dialer.Id);
                AssertDialerData(dialer, createdDialer);

                var allDialers = await Fixture.DialersService.GetAllDialers();
                Assert.Equal(oldDialerCount + 1, allDialers.Count());

                //Update and check created dialer
                var dialerDataForUpdate = CreateDialerDataForUpdate();
                dialerDataForUpdate.Id = createdDialer.Id;
                result = await Fixture.DialersService.UpdateDialer(dialerDataForUpdate);
                Assert.True(result.IsSuccessStatusCode);
                var dialerAfterUpdate = await Fixture.DialersService.GetDialer(dialer.Id);
                AssertDialerData(dialerDataForUpdate, dialerAfterUpdate);
                
                //Delete created dialer and check that it was deleted
                await Fixture.DialersService.DeleteDialer(createdDialer.Id);
                var dialerAfterDelete = await Fixture.DialersService.GetDialer(dialer.Id);
                Assert.Null(dialerAfterDelete);

                var newDialerCount = (await Fixture.DialersService.GetAllDialers()).Count();
                Assert.Equal(oldDialerCount, newDialerCount);
            }
        }
        
        [Fact]
        public async Task NoDialers_AddDialer_DefaultSurveyParametersInitialized()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var companyId = Fixture.TestCompanyId;
                
                var allDialers = await Fixture.DialersService.GetAllDialers();
                foreach (var dialer in allDialers)
                {
                    await Fixture.DialersService.DeleteDialer(dialer.Id);
                }
                allDialers = await Fixture.DialersService.GetAllDialers();
                Assert.Empty(allDialers);

                var dbContext = CatiDatabaseContextFactory.Create(companyId);

                var defaultSettings = dbContext.BvSystemSettings.SingleOrDefault(x => x.SystemName == "Dialer.DefaultSurveyParameters");
                if (defaultSettings?.Value != null)
                {
                    defaultSettings.Value = null;
                    dbContext.BvSystemSettings.Update(defaultSettings);
                    await dbContext.SaveChangesAsync();
                }

                var defaultSettings2 = dbContext.BvSystemSettings.SingleOrDefault(x => x.SystemName == "Dialer.DefaultSurveyParameters");
                Assert.Null(defaultSettings2.Value);
                
                var newDialer = Fixture.CreateNewDialerData();
                var result = await Fixture.DialersService.AddDialer(newDialer);
                Assert.True(result.IsSuccessStatusCode);
               
                defaultSettings2 = dbContext.BvSystemSettings.SingleOrDefault(x => x.SystemName == "Dialer.DefaultSurveyParameters");
                Assert.NotNull(defaultSettings2.Value);
                var parameters = DialerParametersSerializer.DeserializeDialerParameters(defaultSettings2.Value);
                Assert.NotNull(parameters);
            }
        }

        [Fact]
        public async Task AddUpdateDeleteDialersWithWrongParameters()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                //try to add, update and delete dialers with wrong and unexisting id
                var testResult = await Fixture.DialersService.AddDialer(new Dialer());
                Assert.Equal(HttpStatusCode.BadRequest, testResult.StatusCode);

                testResult = await Fixture.DialersService.UpdateDialer(new Dialer());
                Assert.Equal(HttpStatusCode.BadRequest, testResult.StatusCode);

                testResult = await Fixture.DialersService.DeleteDialer(0);
                Assert.Equal(HttpStatusCode.BadRequest, testResult.StatusCode);

                testResult = await Fixture.DialersService.UpdateDialer(new Dialer { Id = 100 });
                Assert.Equal(HttpStatusCode.BadRequest, testResult.StatusCode);
            }
        }

        [Fact]
        public async Task GetSupportedDialerFeaturesForSingleDialer_OKExpected()
        {
            int dialerId = await GetFirstDialerId();
            
            var catiSupervisorContext = await Fixture.CreateUserContextWithSystemCatiSuperviseResourcesPermission();
            using (Fixture.CreateScope(catiSupervisorContext))
            {
                var response = await Fixture.DialersService.GetSupportedFeatures(dialerId);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.NotNull(response.Content);
            }
        }
        
        [Fact]
        public async Task SupervisorContext_GetSupportedDialerFeaturesForCompany_OKExpected()
        {
            await GetFirstDialerId();//ensure there is at least one dialer
            
            var catiSupervisorContext = await Fixture.CreateUserContextWithSystemCatiSuperviseResourcesPermission();
            using (Fixture.CreateScope(catiSupervisorContext))
            {
                await GetSupportedDialerFeaturesForCompany_OKExpected(null);
            }
        }
        
        [Fact]
        public async Task TrustedSubsystem_GetSupportedDialerFeaturesForCompany_OKExpected()
        {
            await GetFirstDialerId();//ensure there is at least one dialer
            
            var trustedSubsystemContext = await Fixture.GetTrustedSubsystemContext();
            using (Fixture.CreateScope(trustedSubsystemContext))
            {
                await GetSupportedDialerFeaturesForCompany_OKExpected(Fixture.TestCompanyId);
            }
        }

        private async Task GetSupportedDialerFeaturesForCompany_OKExpected(int? companyId)
        {
            var response = await Fixture.DialersService.GetSupportedFeaturesForCompany(companyId);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var features = response.Content;
            Assert.NotNull(features.CustomIvrPipeline);
            Assert.NotNull(features.IsBargingSupported);
            Assert.NotNull(features.IsCoachingSupported);
            Assert.NotNull(features.IsInboundSupported);
            Assert.NotNull(features.IsExternalTransferSupported);
            Assert.NotNull(features.IsInternalTransferSupported);
            Assert.NotNull(features.IsMonitoringMuteSupported);
            Assert.NotNull(features.IsAudioContentDownloadSupported);
            Assert.NotNull(features.IsIVRSupported);
            Assert.NotNull(features.IsSoftphoneSingleSignOnSupported);
        }


        [Fact]
        public async Task GetAudioFile_GetResult()
        {
            int dialerId = await GetFirstDialerId();
            
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var response = await Fixture.RecordedInterviewsService.GetAudioFile(dialerId, "http://localhost/audio/fileName.xxx");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.NotNull(response.Content.Headers.ContentType);
                Assert.Equal("application/octet-stream", response.Content.Headers.ContentType.MediaType);
            }
        }

        private async Task<int> GetFirstDialerId()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var dialers = (await Fixture.DialersService.GetAllDialers()).ToList();
                int dialerId;
                if (dialers.Any())
                {
                    dialerId = dialers[0].Id;
                }
                else
                {
                    var dialer = Fixture.CreateNewDialerData();
                    await Fixture.DialersService.AddDialer(dialer);
                    dialerId = dialer.Id;
                }

                return dialerId;
            }
        }
        

        private static Dialer CreateDialerDataForUpdate()
        {
            var random = new Random();
            return new Dialer
            {
                Name = "UpdateTestDialer" + random.Next(),
                WhiteList = ["192.168.0.3", "192.168.0.4"],
                DialType = DialType.Cellphone,
                IsActive = false,
                DialerConfigurationType = DialerConfigurationType.Sytel,
                DialerConnectionParameters = new Dictionary<string, string>
                {
                    {"serviceAddress", "UpdateTestServiceAddress"},
                    {"serviceEndpoint", "UpdateDialerServiceEndpointHttp"}
                },
                DialerConfigurationParameters = new Dictionary<string, string>
                {
                    {"supportedPersonModes", "Automatic,Manual"},
                    {"isReloginNeededOnCampaignChange", "False"},
                    {"isHangUpSupported", "False"},
                    {"isPauseOrResumePlaybackSupported", "False"},
                    {"isToggleAgentListensToPlaybackOrRespondentSupported", "False"},
                    {"isDynamicExtensionNumberAllowedForLocalAgents", "False"},
                    {"isDynamicExtensionNumberAllowedForRemoteAgents", "False"},
                }
            };
        }

        private static void AssertDialerData(Dialer expectedDialerData, Dialer actualDialerData)
        {
            Assert.Equal(expectedDialerData.Id, actualDialerData.Id);
            Assert.Equal(expectedDialerData.Name, actualDialerData.Name);
            Assert.Equal(string.Join(";", expectedDialerData.WhiteList), string.Join(";", actualDialerData.WhiteList));
            Assert.Equal(expectedDialerData.DialType, actualDialerData.DialType);
            Assert.Equal(expectedDialerData.IsActive, actualDialerData.IsActive);
            Assert.Equal(expectedDialerData.DialerConfigurationType, actualDialerData.DialerConfigurationType);
            AssertDialersParameters(expectedDialerData.DialerConfigurationParameters, actualDialerData.DialerConfigurationParameters);
            AssertDialersParameters(expectedDialerData.DialerConnectionParameters, actualDialerData.DialerConnectionParameters);
        }

        private static void AssertDialersParameters(Dictionary<string, string> expectedDialerParameters,
            Dictionary<string, string> actualDialerParameters)
        {
            Assert.Equal(expectedDialerParameters.Count, actualDialerParameters.Count);

            foreach (var actualDialerParameter in actualDialerParameters)
            {
                var expectedDialerParameter = expectedDialerParameters.First(x => x.Key == actualDialerParameter.Key);
                Assert.Equal(expectedDialerParameter.Value, actualDialerParameter.Value);
            }
        }
    }
}
