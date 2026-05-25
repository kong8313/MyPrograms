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

public class LinkedInterviewsTests : IntegrationTestBase<ServicesFixture>, IClassFixture<ServicesFixture>
{
    private static readonly SharedSurvey TestSurvey = new();
    private readonly InterviewerQueries _interviewerQueries = new();
    private readonly BBCCQueries _bbccQueries = new();

    public LinkedInterviewsTests(ServicesFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }
    
    [Fact]
    public async Task GetLinkedInterview_UserScope_Forbidden()
    {
        var context = await new TestData
        {
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly }]
        }.CreateAsync(Fixture);
        
        var interviewerId = context.Persons["P1"].Id;
        
        using (Fixture.CreateScope(Fixture.User))
        {
            var result = await Fixture.LinkedInterviewsClient.GetLinkedInterviews(context.Company.Id, interviewerId);
            Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        }
    }

    [Fact]
    public async Task GetLinkedInterview_TrustedScope_WithoutCompanyId_Error()
    {
        var context = await new TestData
        {
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly }]
        }.CreateAsync(Fixture);
        
        var interviewerId = context.Persons["P1"].Id;
        
        var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(supervisorApiReadContext))
        {
            var result = await Fixture.LinkedInterviewsClient.GetLinkedInterviews(interviewerId);
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
        }
    }
    
    [Fact]
    public async Task GetLinkedInterview_TrustedScope_Success()
    {
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(TestSurvey) {
                    Tag = "S1",
                    Interviews =
                    [
                        new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.Scheduled } },
                        new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call { State = CallState.Scheduled } }
                    ]
                }
            ],
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly }]
        }.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var interviewerId = context.Persons["P1"].Id;
        var interview1 = context.Interviews["S1.I1"];
        var interview2 = context.Interviews["S1.I2"];
        
        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview1.Id);
        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview2.Id);
        
        await _bbccQueries.EmulateBBCCLogin(
            interviewerId, context.Company.Id, false, 0, survey.SurveyId, interview1.Id);

        var linkedChain = $"[{{\"Id\":{1},\"SurveyId\":{survey.SurveyId},\"InterviewId\":{interview2.Id}}}]";
        await Fixture.UpdateLinkedChainInBvTask(context.Company.Id, survey.SurveyId, interviewerId, linkedChain);
        
        var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(supervisorApiReadContext))
        {
            var result = await Fixture.LinkedInterviewsClient.GetLinkedInterviews(
                context.Company.Id, interviewerId);
            
            var interviews = result.Content;
            Assert.Single(interviews);
            Assert.Equal(interview2.Data.TelephoneNumber, interviews[0].TelephoneNumber);
        }
    }
    
    [Fact]
    public async Task SetNextLinkedInterviewToPrevious_TrustedScope_Success()
    {
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(TestSurvey) {
                    Tag = "S1",
                    Interviews =
                    [
                        new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.Scheduled } },
                        new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call { State = CallState.Scheduled } }
                    ]
                }
            ],
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly }]
        }.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var interviewerId = context.Persons["P1"].Id;
        var interview1 = context.Interviews["S1.I1"];
        var interview2 = context.Interviews["S1.I2"];
        
        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview1.Id);
        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview2.Id);
        
        await _bbccQueries.EmulateBBCCLogin(
            interviewerId, context.Company.Id, false, 0, survey.SurveyId, interview1.Id);

        var linkedChain = $"[{{\"Id\":{1},\"SurveyId\":{survey.SurveyId},\"InterviewId\":{interview2.Id}}}]";
        await Fixture.UpdateLinkedChainInBvTask(context.Company.Id, survey.SurveyId, interviewerId, linkedChain);
        
        var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(supervisorApiReadContext))
        {
            var result = await Fixture.LinkedInterviewsClient.SetNextLinkedInterviewToPrevious(
                context.Company.Id, interviewerId);
            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);

            var call = await Fixture.GetCall(context.Company.Id, survey.SurveyId, interview2.Id);
            var task = await Fixture.GetTask(context.Company.Id, survey.SurveyId, interviewerId);
            
            Assert.NotEqual(0, call.ShiftTypeId);
            Assert.Equal(call.Id, task.LinkedCallId);
        }
    }
    
     [Fact]
    public async Task SetNextLinkedInterview_TrustedScope_Success()
    {
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(TestSurvey) {
                    Tag = "S1",
                    Interviews =
                    [
                        new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.Scheduled } },
                        new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call { State = CallState.Scheduled } }
                    ]
                }
            ],
            Persons = [new Person { Tag="P1", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly }]
        }.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var interviewerId = context.Persons["P1"].Id;
        var interview1 = context.Interviews["S1.I1"];
        var interview2 = context.Interviews["S1.I2"];
        
        await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, interviewerId, survey.SurveyId, interview2.Id);
        
        await _bbccQueries.EmulateBBCCLogin(
            interviewerId, context.Company.Id, false, 0, survey.SurveyId, interview1.Id);
        
        var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(supervisorApiReadContext))
        {
            var result = await Fixture.LinkedInterviewsClient.SetNextLinkedInterview(survey.ProjectId, interview2.Id,  context.Company.Id, interviewerId);
            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);

            var call = await Fixture.GetCall(context.Company.Id, survey.SurveyId, interview2.Id);
            var task = await Fixture.GetTask(context.Company.Id, survey.SurveyId, interviewerId);
            
            Assert.Equal(call.Id, task.LinkedCallId);
        }
    }
}