using System.Collections.Generic;
using System.Net;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.NetCore.Cati.TestFramework.Fixtures;
using Newtonsoft.Json;
using xRetry;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    /// <summary>
    /// These tests modify the 'InterviewerPassword.IsChangeAfterFirstLoginRequired' setting, which may cause other tests to fail randomly.
    /// Therefore, they should be run in a separate test class with the DialerSpecificTests collection on a dedicated
    /// company named 'TestCompany(TelephonyTests)'.
    /// </summary>
    [Collection(TestCollections.DialerSpecificTests)]
    public class ConsoleNotParallelTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        private readonly DialerSpecificTestsCollectionFixture _companyNameFixture;
        
        public ConsoleNotParallelTests(FixtureImp fixture, ITestOutputHelper outputHelper, DialerSpecificTestsCollectionFixture companyNameFixture) : base(outputHelper, fixture)
        {
            _companyNameFixture = companyNameFixture;
        }
        
        [Fact]
        public async Task AccountNeedsPasswordChange_MessageSent_PasswordChanged_Login()
        {
            var context = await new TestData
            {
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } },
                SystemSettings = new Dictionary<string, object>(){
                    { "InterviewerPassword.IsChangeAfterFirstLoginRequired", true },
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                try
                {
                    var response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
                    {
                        CompanyAlias = context.Company.Data.Name,
                        Login = context.Persons["P1"].Data.Name,
                        Password = "WrongPWD"
                    });

                    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

                    response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
                    {
                        CompanyAlias = context.Company.Data.Name,
                        Login = context.Persons["P1"].Data.Name,
                        Password = "CorrectPassword"
                    });

                    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                    var messageData =
                        JsonConvert.DeserializeObject<MessageData>(await response.Content.ReadAsStringAsync());
                    Assert.Equal("passwordNeedsChange", messageData.Message);

                    response = await scope.GetService<IInterviewerApi>().ChangePasswordAsync(new ChangePasswordData
                    {
                        CompanyAlias = context.Company.Data.Name,
                        Login = context.Persons["P1"].Data.Name,
                        Password = "CorrectPassword",
                        NewPassword = "NewPassword!"
                    });

                    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

                    response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
                    {
                        CompanyAlias = context.Company.Data.Name,
                        Login = context.Persons["P1"].Data.Name,
                        Password = "NewPassword!"
                    });

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                }
                finally
                {
                    var db = scope.GetService<DataBaseQueries>();
                    await db.RemoveSettingAsync(context.Company.Id, "InterviewerPassword.IsChangeAfterFirstLoginRequired");
                }
            }
        }
    }
}