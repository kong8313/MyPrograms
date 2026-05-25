using System.Net;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class SetVersionTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public SetVersionTest(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task SetBbccVersion()
        {
            await new TestData().CreateAsync(Fixture);

            using var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync());
            var response = await scope2.GetService<IInterviewerApi>().SetClientVersionAsync("1.2.3");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}