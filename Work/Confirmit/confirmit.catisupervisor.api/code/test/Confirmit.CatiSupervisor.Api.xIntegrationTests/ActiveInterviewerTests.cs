using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class ActiveInterviewerTests : IntegrationTestBase<ServicesFixture>, IClassFixture<ServicesFixture>
{
    private static readonly SharedSurvey TestSurvey = new();

    private readonly InterviewerQueries _interviewerQueries = new();
    private readonly BBCCQueries _bbccQueries = new();

    public ActiveInterviewerTests(ServicesFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }
    
    [Fact]
    public async Task CallToTrustedInterviewers_UserScope_Forbidden()
    {
        using (Fixture.CreateScope(Fixture.User))
        {
            var result = await Fixture.ActiveInterviewerSessionsClient.GetActiveInterviewerSession(1, Fixture.TestCompanyId);
            Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        }
    }

    [Fact]
    public async Task CallToTrustedInterviewers_TrustedScope_WithoutCompanyId_Error()
    {
        var context = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(context))
        {
            var result = await Fixture.ActiveInterviewerSessionsClient.GetActiveInterviewerSession(1);
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
        }
    }
    
    [Fact]
    public async Task GetInterviewer_TrustedScope_Success()
    {
        var personName = "GetInterviewerPersonName" + Guid.NewGuid();
        var personDisplayName = "GetInterviewerPersonDisplayName" + Guid.NewGuid();
        
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(TestSurvey) {
                    Tag = "S1",
                    Interviews =
                    [
                        new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, 
                            Call = new Call { State = CallState.Scheduled } }
                    ]
                }
            ],
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly, Name = personName }]
        }.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var interviewerId = context.Persons["P1"].Id;
        var interview1 = context.Interviews["S1.I1"];

        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview1.Id);
        await _interviewerQueries.UpdateDisplayName(context.Company.Id, interviewerId, personDisplayName);
        
        await _bbccQueries.EmulateBBCCLogin(
            interviewerId, context.Company.Id, false, 0, survey.SurveyId, interview1.Id);
        
        var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(supervisorApiReadContext))
        {
            var interviewer = await Fixture.ActiveInterviewerSessionsClient.GetActiveInterviewerSession(interviewerId, context.Company.Id);
            Assert.Equal(interviewerId, interviewer.Content.InterviewerId);
            Assert.Equal(personName, interviewer.Content.InterviewerName);
            Assert.Equal(personDisplayName, interviewer.Content.InterviewerDisplayName);
        }
    }
}