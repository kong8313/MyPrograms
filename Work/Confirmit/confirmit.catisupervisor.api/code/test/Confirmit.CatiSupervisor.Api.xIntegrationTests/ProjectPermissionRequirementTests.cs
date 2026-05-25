using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.Configuration;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.Security.Crypto;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class ProjectPermissionRequirementTests : IntegrationTestBase<ProjectPermissionRequirementFixture>, IClassFixture<ProjectPermissionRequirementFixture>
{
    public ProjectPermissionRequirementTests(ITestOutputHelper outputHelper, ProjectPermissionRequirementFixture fixture) : base(outputHelper, fixture)
    {
    }


    [Fact]
    public async Task GetSurveyFromAnotherCompany_ProjectPermissionCheckedCorrectly()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1"
                }
            ],
            Company = Fixture.GetCompanyWithDialer()
        }.CreateAsync(Fixture);

        var projectId = context.Surveys["S1"].Data.ProjectId;

        var stringEncryption = new StringEncryption(ConfirmitConfiguration.GetStringValue("Aes128Key", string.Empty));
        var catiCompanyHeader = stringEncryption.EncryptString(context.Company.Id.ToString());
        
        var prosUser = await Fixture.CreatProsCatiAdministratorUser(Fixture.TestCompanyName);
        using (Fixture.CreateScope(prosUser))
        {
            var response = await Fixture.SurveysService.GetByIdInAnotherCompany(projectId, catiCompanyHeader);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var normalUser = await Fixture.CreatCatiAdministratorUser(Fixture.TestCompanyName);
        using (Fixture.CreateScope(normalUser))
        {
            var response = await Fixture.SurveysService.GetByIdInAnotherCompany(projectId, catiCompanyHeader);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}