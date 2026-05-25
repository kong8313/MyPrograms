using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.Rest.Resource;
using Newtonsoft.Json;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class HubSynchronizationTests : IntegrationTestBase<HubsSyncFixture>, IClassFixture<HubsSyncFixture>
{
    public HubSynchronizationTests(HubsSyncFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task GetHubsForSync_Forbidden()
    {
        using (Fixture.CreateScope(Fixture.User))
        {
            var top = 10;
            var skip = 0;
            var orderBy = "HubId";
            var response =  await Fixture.HubSynchronizationService.GetHubsWithSynchronization(top, skip, orderBy, "");
            
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact(Skip = "Until Backend is released (5168)")]
    public async Task GetHubsForSync_Empty_AddAndEdit_GetHubsForSync_Correct()
    {
        using (var scope = Fixture.CreateScopeForCatiAdministrateContext())
        {
            var top = 10;
            var skip = 0;
            var orderBy = "HubId";
            var filter = "1 eq 1";
            var response =  await Fixture.HubSynchronizationService.GetHubsWithSynchronization(top, skip, orderBy, filter);
            
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            var records = JsonConvert.DeserializeObject<ODataQueryResult<SynchronizedHubDto>>(json);
            Assert.Equal(0, records.TotalCount);
            Assert.Empty(records.Items);

            var hubForSyncExpected = new HubSynchronizationDto()
            {
                HubId = 1,
                CallHistorySyncType = CallHistorySyncType.None,
                ShouldSyncBreaks = true,
                ShouldSyncSessions = false
            };
            
            var notSyncedHubsResponse =  await Fixture.HubSynchronizationService.GetHubsWithoutSynchronization("");
            
            Assert.Equal(HttpStatusCode.OK, notSyncedHubsResponse.StatusCode);
            
            var result =  await Fixture.HubSynchronizationService.AddHubForCatiDataSynchronization(hubForSyncExpected);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            
            response =  await Fixture.HubSynchronizationService.GetHubsWithSynchronization(top, skip, orderBy, filter);
            json = await response.Content.ReadAsStringAsync();
            records = JsonConvert.DeserializeObject<ODataQueryResult<SynchronizedHubDto>>(json);
            Assert.Equal(1, records.TotalCount);
            Assert.Single(records.Items);
            var hubForSyncActual = records.Items.FirstOrDefault();
            
            Assert.Equal(hubForSyncExpected.HubId, hubForSyncActual.HubId);
            Assert.Equal(hubForSyncExpected.CallHistorySyncType, hubForSyncActual.CallHistorySyncType);
            Assert.Equal(hubForSyncExpected.ShouldSyncBreaks, hubForSyncActual.ShouldSyncBreaks);
            Assert.Equal(hubForSyncExpected.ShouldSyncSessions, hubForSyncActual.ShouldSyncSessions);
            Assert.True(hubForSyncActual.ForceSyncBreaks);
            Assert.True(hubForSyncActual.ForceSyncSessions);
            Assert.True(hubForSyncActual.ForceSyncCallHistory);

            hubForSyncExpected.ShouldSyncBreaks = false;
            hubForSyncExpected.ShouldSyncSessions = false;
            
            //Can't add same hub twice
            result =  await Fixture.HubSynchronizationService.AddHubForCatiDataSynchronization(hubForSyncExpected);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            
            result =  await Fixture.HubSynchronizationService.ChangeHubSynchronizationSettings(hubForSyncExpected.HubId, hubForSyncExpected);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            
            response =  await Fixture.HubSynchronizationService.GetHubsWithSynchronization(top, skip, orderBy, filter);
            json = await response.Content.ReadAsStringAsync();
            records = JsonConvert.DeserializeObject<ODataQueryResult<SynchronizedHubDto>>(json);
            Assert.Equal(1, records.TotalCount);
            Assert.Single(records.Items);
            hubForSyncActual = records.Items.FirstOrDefault();
            
            Assert.Equal(hubForSyncExpected.HubId, hubForSyncActual.HubId);
            Assert.Equal(hubForSyncExpected.CallHistorySyncType, hubForSyncActual.CallHistorySyncType);
            Assert.Equal(hubForSyncExpected.ShouldSyncBreaks, hubForSyncActual.ShouldSyncBreaks);
            Assert.Equal(hubForSyncExpected.ShouldSyncSessions, hubForSyncActual.ShouldSyncSessions);
            Assert.True(hubForSyncActual.ForceSyncBreaks);
            Assert.True(hubForSyncActual.ForceSyncSessions);
            Assert.True(hubForSyncActual.ForceSyncCallHistory);
            
            result = await Fixture.HubSynchronizationService.RemoveHubFromSynchronization(hubForSyncExpected.HubId);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            
            response =  await Fixture.HubSynchronizationService.GetHubsWithSynchronization(top, skip, orderBy, filter);
            json = await response.Content.ReadAsStringAsync();
            records = JsonConvert.DeserializeObject<ODataQueryResult<SynchronizedHubDto>>(json);
            Assert.Equal(0, records.TotalCount);
            Assert.Empty(records.Items);
        }
    }
}