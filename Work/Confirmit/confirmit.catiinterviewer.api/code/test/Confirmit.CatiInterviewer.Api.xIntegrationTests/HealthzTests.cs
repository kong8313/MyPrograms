using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class HealthzTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public HealthzTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task Ready()
        {
            using (var scope = Fixture.CreateScope())
            {
                var healthz = scope.GetService<IHealthz>();
                var response = await healthz.GetReady();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact]
        public async Task Live()
        {
            using (var scope = Fixture.CreateScope())
            {
                var healthz = scope.GetService<IHealthz>();
                var response = await healthz.GetLive();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }
    }
}
