using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyActivityTests : IntegrationTestBase<SurveyActivityFixture>, IClassFixture<SurveyActivityFixture>
{
    private readonly BBCCQueries _bbccQueries = new();

    public SurveyActivityTests(ITestOutputHelper outputHelper, SurveyActivityFixture fixture) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task EmulateBBCCLoginAndLogout_GetActiveInterviewersCount_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1"
                }
            ],
            Persons =
            [
                new Person() {
                    Tag = "P1"
                },
                new Person() {
                    Tag = "P2"
                }
            ]
        }.CreateAsync(Fixture);


        var user = await Fixture.CreateUserAsync([], context, true);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context);

        var projectId = context.Surveys["S1"].ProjectId;
        var surveyId = context.Surveys["S1"].SurveyId;
        var interviewer1Id = context.Persons["P1"].Id;
        var interviewer2Id = context.Persons["P2"].Id;
        
        using (Fixture.CreateScope(user))
        {
            var activeInterviewersCount = await Fixture.SurveyActivityService.GetActiveInterviewersCount(projectId);
            Assert.Equal(0, activeInterviewersCount);

            await _bbccQueries.EmulateBBCCLogin(interviewer1Id, user.CompanyId, surveySid: surveyId);
            
            activeInterviewersCount = await Fixture.SurveyActivityService.GetActiveInterviewersCount(projectId);
            Assert.Equal(1, activeInterviewersCount);
            
            await _bbccQueries.EmulateBBCCLogin(interviewer2Id, user.CompanyId, surveySid: surveyId);
            
            activeInterviewersCount = await Fixture.SurveyActivityService.GetActiveInterviewersCount(projectId);
            Assert.Equal(2, activeInterviewersCount);
            
            
            await _bbccQueries.EmulateBBCCLogout(interviewer2Id, user.CompanyId);
            
            activeInterviewersCount = await Fixture.SurveyActivityService.GetActiveInterviewersCount(projectId);
            Assert.Equal(1, activeInterviewersCount);
            
              
            await _bbccQueries.EmulateBBCCLogout(interviewer1Id, user.CompanyId);
            
            activeInterviewersCount = await Fixture.SurveyActivityService.GetActiveInterviewersCount(projectId);
            Assert.Equal(0, activeInterviewersCount);
        }
    }
}