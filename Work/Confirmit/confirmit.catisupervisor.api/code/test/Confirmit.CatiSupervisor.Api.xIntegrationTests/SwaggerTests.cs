using System.Net;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class SwaggerTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {

        public SwaggerTests(FixtureImp fixture, ITestOutputHelper outputHelper):base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task Ok()
        {
            if (!ConfirmitConfiguration.ServiceDocumentationEnabled)
                return;

            using (var scope = Fixture.CreateScope())
            {
                var swagger = scope.GetService<ISwagger>();
                //make sure swagger page works
                var response = await swagger.Get();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                //make sure swagger json file generates the document
                var JsonResponse = await swagger.GetJson();
                Assert.Equal(HttpStatusCode.OK, JsonResponse.StatusCode);
            }
        }
    }
}