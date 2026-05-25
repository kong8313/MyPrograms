using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class CallCentersTests : IntegrationTestBase<CallCentersImp>, IClassFixture<CallCentersImp>
    {
        public CallCentersTests(CallCentersImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetCurrentCallCenter()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var currentCallCenter = await Fixture.CallCentersClient.GetCurrent();
                int[] dialersId = [];

                var defaultCallCenter = new BvCallCenterWithDialerIds
                {
                    Id = 1,
                    // Check DialerId comes from DialerIds
                    DialerId = 0,
                    DialerIds = dialersId,
                    LocalTimezoneId = 1,
                    Name = "Default",
                    Description = "Default call center",
                    IsDefault = true,
                    CanBeDeleted = false
                };

                Assert.Equal(currentCallCenter.Id, currentCallCenter.Id);
                Assert.Equal(defaultCallCenter.DialerId, currentCallCenter.DialerId);
                Assert.Equal(defaultCallCenter.LocalTimezoneId, currentCallCenter.LocalTimezoneId);
                Assert.Equal(defaultCallCenter.Name, currentCallCenter.Name);
                Assert.Equal(defaultCallCenter.Description, currentCallCenter.Description);
                Assert.Equal(defaultCallCenter.CanBeDeleted, currentCallCenter.CanBeDeleted);
                Assert.Equal(defaultCallCenter.IsDefault, currentCallCenter.IsDefault);
                Assert.Equal(defaultCallCenter.DialerIds.Length, currentCallCenter.DialerIds.Length);

                var timezoneService = scope.GetService<ITimezoneService>();
                var timeSpan = await timezoneService.GetDifferenceFromUtc(Fixture.TestCompanyId, defaultCallCenter.LocalTimezoneId);
                var timeZoneUtcBiasMinutes = Convert.ToInt32(timeSpan.TotalMinutes);
                Assert.Equal(timeZoneUtcBiasMinutes, currentCallCenter.TimeZoneUtcBiasMinutes);
            }
        }
        
        [Fact]
        public async Task CreateNewCallCenter()
        {
            var newCallCenter = new NewCallCenterModel() {
                Name = "TestCallCenter",
                Description = "Call center for test",
                DialerId = 0,
                HidePii = true,
                LocalTimezoneId = 1
            };
            
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var response = await Fixture.CallCentersClient.CreateCallCenter(newCallCenter);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode );
            }

            var catiAdmin =  await Fixture.CreateUserContextWithSystemCatiAdministratePermission();
            
            using (var scope = Fixture.CreateScope(catiAdmin))
            {
                var response = await Fixture.CallCentersClient.CreateCallCenter(newCallCenter);
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                var createdCallCenter = response.Content;
                
                Assert.Equal(newCallCenter.Name, createdCallCenter.Name);
                Assert.Equal(newCallCenter.Description, createdCallCenter.Description);
                Assert.Equal(newCallCenter.HidePii, createdCallCenter.HidePii);
                Assert.Equal(newCallCenter.DialerId, createdCallCenter.DialerId);
                Assert.Equal(newCallCenter.LocalTimezoneId, createdCallCenter.LocalTimezoneId);
                Assert.False(createdCallCenter.CanBeDeleted);
                Assert.False(createdCallCenter.IsDefault);
                
                var allCallCenters =  await Fixture.CallCentersClient.GetAll();
                createdCallCenter = allCallCenters.Single(x => x.Id == createdCallCenter.Id);
                
                Assert.Equal(newCallCenter.Name, createdCallCenter.Name);
                Assert.Equal(newCallCenter.Description, createdCallCenter.Description);
                Assert.Equal(newCallCenter.HidePii, createdCallCenter.HidePii);
                Assert.Equal(newCallCenter.LocalTimezoneId, createdCallCenter.LocalTimezoneId);
                Assert.False(createdCallCenter.CanBeDeleted);
                Assert.False(createdCallCenter.IsDefault);
            }
        }

        [Fact]
        public async Task CreateNewCallCenterWithWrongLocalTimeZone_CallCenterWithDefaultLocalTimezoneCreated()
        {
            var newCallCenter = new NewCallCenterModel {
                Name = "TestCallCenter2",
                Description = "Call center for test2",
                DialerId = 0,
                HidePii = false,
                LocalTimezoneId = 0
            };
            
            var catiAdmin =  await Fixture.CreateUserContextWithSystemCatiAdministratePermission();
            using (var scope = Fixture.CreateScope(catiAdmin))
            {
                var defaultTimezoneId = await Fixture.GetDefaultCallCenterTimezoneId();
                
                var response = await Fixture.CallCentersClient.CreateCallCenter(newCallCenter);
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                var createdCallCenter = response.Content;
                
                Assert.Equal(newCallCenter.Name, createdCallCenter.Name);
                Assert.Equal(newCallCenter.Description, createdCallCenter.Description);
                Assert.Equal(newCallCenter.HidePii, createdCallCenter.HidePii);
                Assert.Equal(defaultTimezoneId, createdCallCenter.LocalTimezoneId);
            }
        }
        
        [Fact]
        public async Task GetAllCallCenters()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var callCentersList = await Fixture.CallCentersClient.GetAll();

                Assert.NotNull(callCentersList);
                Assert.True(callCentersList.Count > 0);
            }
        }

        [Fact]
        public async Task AssignCurrentUserToCallCenter()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var response = await Fixture.CallCentersClient.AssignCurrentUserToCallCenter(1);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            }

            var catiAdmin = await Fixture.CreateUserContextWithSystemCatiAdministratePermission();

            using (var scope = Fixture.CreateScope(catiAdmin))
            {
                var response = await Fixture.CallCentersClient.AssignCurrentUserToCallCenter(1);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var currentCallCenter = await Fixture.CallCentersClient.GetCurrent();
                Assert.Equal(1, currentCallCenter.Id);
            }
        }

        [Fact]
        public async Task AssignCurrentUserToNonExistingCallCenter()
        {
            var catiAdmin = await Fixture.CreateUserContextWithSystemCatiAdministratePermission();

            using (var scope = Fixture.CreateScope(catiAdmin))
            {
                var response = await Fixture.CallCentersClient.AssignCurrentUserToCallCenter(999999);
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }
        }
    }
}