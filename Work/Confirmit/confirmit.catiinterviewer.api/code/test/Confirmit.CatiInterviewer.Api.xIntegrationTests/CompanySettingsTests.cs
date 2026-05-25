using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Newtonsoft.Json;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

[Collection(TestCollections.IsolatedTests)]
public class CompanySettingsTests: IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    private IsolatedTestCompanyCollectionFixture _companyNameFixture;
    
    public CompanySettingsTests(ITestOutputHelper outputHelper, FixtureImp fixture, IsolatedTestCompanyCollectionFixture companyNameFixture) : base(outputHelper, fixture)
    {
        _companyNameFixture = companyNameFixture;
    }
    
    [Fact]
    public async Task Auth_ExceededMaxConcurrentInterviewers_BadRequestWithMessage()
    {
        var context = await new TestData
        {
            Persons = new[]
            {
                new Person {Tag = "P1", Password = "CorrectPassword"},
                new Person {Tag = "P2", Password = "Password"}
            },
            Company = new Company
            {
                Name = _companyNameFixture.TestCompanyName,
                MaxConcurrentInterviewers = 1,
                Isolated = true
            }
        }.CreateAsync(Fixture);

        using (var scope = await Fixture.CreateConsoleScopeAsync())
        {
            var response1 = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
            {
                CompanyAlias = context.Company.Data.Name,
                Login = context.Persons["P1"].Data.Name,
                Password = "CorrectPassword"
            });

            Assert.Equal(HttpStatusCode.OK, response1.StatusCode);

            var response2 = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
            {
                CompanyAlias = context.Company.Data.Name,
                Login = context.Persons["P2"].Data.Name,
                Password = "Password"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);

            var messageData =
                JsonConvert.DeserializeObject<MessageData>(await response2.Content.ReadAsStringAsync());

            Assert.Equal("exceededMaximumCatiInterviewersCount", messageData.Message);

            await scope.GetService<IInterviewerApi>().LogOutAsync(new AuthData
            {
                CompanyAlias = context.Company.Data.Name,
                Login = context.Persons["P1"].Data.Name,
                Password = "CorrectPassword"
            });
        }
    }
}