using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class AdminTests : IntegrationTestBase<AdminFixture>, IClassFixture<AdminFixture>
    {
        public AdminTests(ITestOutputHelper outputHelper, AdminFixture fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task RemoveDatabaseAfterInstanceDeinitialization()
        {
            using (Fixture.CreateScope(Fixture.Admin))
            {
                int companyId = await Fixture.CreateTestCatiDatabase();

                Assert.True(await Fixture.DoesCatiDatabaseExist(companyId));
                Assert.True(await Fixture.DoesCompanyExistInDeletedCatiDatabases(companyId));

                await Fixture.AdminService.RemoveCatiInstanceDatabase(companyId);

                Assert.False(await Fixture.DoesCatiDatabaseExist(companyId));
                Assert.False(await Fixture.DoesCompanyExistInDeletedCatiDatabases(companyId));
            }
        }
    }
}
