using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class TimezonesTests : IntegrationTestBase<TimezoneFixture>, IClassFixture<TimezoneFixture>
    {
        public TimezonesTests(ITestOutputHelper outputHelper, TimezoneFixture fixture) : base(outputHelper, fixture)
        {
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(333333)]
        public async Task ActivateAndGetTimezone_Wrong_TimezoneId(int timezoneId)
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                Refit.ValidationApiException activateTimezoneException = await Assert.ThrowsAsync<Refit.ValidationApiException>(() => Fixture.TimezoneService.ActivateTimezone(timezoneId));
                Assert.Equal(404, (int)activateTimezoneException.StatusCode);

                Refit.ValidationApiException getTimezoneException = await Assert.ThrowsAsync<Refit.ValidationApiException>(() => Fixture.TimezoneService.GetTimezone(timezoneId));
                Assert.Equal(404, (int)getTimezoneException.StatusCode);
            }
        }


        [Theory]
        [InlineData(3)]
        [InlineData(7)]
        public async Task ActivateAndGetTimezone_Correct_TimezoneId(int timezoneId)
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                await Fixture.TimezoneService.ActivateTimezone(timezoneId);
                var timezone = await Fixture.TimezoneService.GetTimezone(timezoneId);

                Assert.NotNull(timezone);
            }
        }

        [Fact]
        public async Task ActivateAndGetCusttomTimezonesTimezone_Correct_TimezoneId()
        {
            var timezonesToActivate = new List<int>() { 3, 8, 28 };

            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                foreach (var timezone in timezonesToActivate)
                {
                    await Fixture.TimezoneService.ActivateTimezone(timezone);
                }
                var timezones = await Fixture.TimezoneService.GetActiveTimezones();

                foreach (var timezone in timezonesToActivate)
                {
                    Assert.Contains(timezones, t => t.Id == timezone);
                }
            }
        }
    }
}
