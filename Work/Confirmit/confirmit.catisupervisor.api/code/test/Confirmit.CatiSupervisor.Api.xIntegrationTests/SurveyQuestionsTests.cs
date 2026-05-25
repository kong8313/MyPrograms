using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Confirmit.SurveyDesign.Model.Quotas;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyQuestionsTests : IntegrationTestBase<SurveyQuestionsFixture>, IClassFixture<SurveyQuestionsFixture>
{
    public SurveyQuestionsTests(ITestOutputHelper outputHelper, SurveyQuestionsFixture fixture) : base(outputHelper, fixture)
    {
    }
    
    private readonly Survey SharedSurvey = new Survey() {
        Tag = "S1",
        Open = true,
        Questions =
        [
            new SingleQuestion() { Name = "q1", Precodes = "1,2", EntityId = "q1" },
            new SingleQuestion() { Name = "q2", Precodes = "1,2", EntityId = "q2" },
            new SingleQuestion() { Name = "q3", Precodes = "1,2", EntityId = "q3" },
            new OpenTextQuestion() { Name = "q4", ReplicateDataForMultimode = true}
        ],
        Quotas =
        [
            new QuotaData() {
                Name = "quota_1", Fields = ["q1"], IsOptimistic = true,
                Cells =
                [
                    new CellData() { Id = 1, Values = "q1=1", Limit = 10, Counter = 4, Priority = QuotaLimitPriority.High},
                    new CellData() { Id = 1, Values = "q1=2", Limit = 10, Counter = 4, Priority = QuotaLimitPriority.High},
                ]
            },
            new QuotaData() {
                Name = "quota_2", Fields = ["q3"], IsOptimistic = false,
                Cells =
                [
                    new CellData() { Id = 1, Values = "q3=1", Limit = 10, Counter = 5, Priority = QuotaLimitPriority.High },
                    new CellData() { Id = 2, Values = "q3=2", Limit = 10, Counter = 6, Priority = QuotaLimitPriority.High },
                ]
            }
        ]
    };

    [Fact]
    public async Task GetSurveyQuestions_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys = [SharedSurvey]
        }.CreateAsync(Fixture);

        var projectId = context.Surveys["S1"].ProjectId;

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var questions = (await Fixture.SurveyQuestions.Get(projectId, false, false)).OrderBy(x => x.Id).ToArray();
            
            Assert.Equal(4, questions.Length);
            Assert.Equal("q1", questions[0].Id);
            Assert.Equal("q2", questions[1].Id);
            Assert.Equal("q3", questions[2].Id);
            Assert.Equal("q4", questions[3].Id);
            
            Assert.Equal("1", questions[0].Answers.ToArray()[0].Text);
            Assert.Equal("1", questions[0].Answers.ToArray()[0].Code);
            Assert.Equal("2", questions[0].Answers.ToArray()[1].Text);
            Assert.Equal("2", questions[0].Answers.ToArray()[1].Code);

            questions = (await Fixture.SurveyQuestions.Get(projectId, true, false)).OrderBy(x => x.Id).ToArray();
            Assert.Equal(3, questions.Length);
            Assert.Equal("q1", questions[0].Id);
            Assert.Equal("q2", questions[1].Id);
            Assert.Equal("q3", questions[2].Id);
        }
    }
    
    [Fact]
    public async Task GetSurveyQuotaQuestions_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys =
            [
                SharedSurvey
            ]
        }.CreateAsync(Fixture);

        var projectId = context.Surveys["S1"].ProjectId;

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var questions = (await Fixture.SurveyQuestions.Get(projectId, false, true)).OrderBy(x => x.Id).ToArray();
            
            Assert.Equal(2, questions.Length);
            Assert.Equal("q1", questions[0].Id);
            Assert.Equal("q3", questions[1].Id);
            
            Assert.Equal("1", questions[0].Answers.ToArray()[0].Text);
            Assert.Equal("1", questions[0].Answers.ToArray()[0].Code);
            Assert.Equal("2", questions[0].Answers.ToArray()[1].Text);
            Assert.Equal("2", questions[0].Answers.ToArray()[1].Code);
            
            Assert.Equal("1", questions[1].Answers.ToArray()[0].Text);
            Assert.Equal("1", questions[1].Answers.ToArray()[0].Code);
            Assert.Equal("2", questions[1].Answers.ToArray()[1].Text);
            Assert.Equal("2", questions[1].Answers.ToArray()[1].Code);
        }
    }
}