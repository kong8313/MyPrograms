using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using xRetry.v3;
using Xunit;
using AgentType = ManagementMultimodeInstance.AgentType;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    [Collection(TestCollections.DialerSpecificTests)]
    public class TrustedInterviewsTestsWithDialer : IntegrationTestBase<TrustedInterviewersFixture>, IClassFixture<TrustedInterviewersFixture>
    {
        private static readonly SharedSurvey Survey1 = new();
        private readonly BBCCQueries _bbccQueries = new();
        
        public TrustedInterviewsTestsWithDialer(TrustedInterviewersFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [RetryFact]
        public async Task StartAndStopVoiceRecording_Success()
        {
            var context = await new TestData
            {
                Dialers = [new PredictiveDialer { Tag = "D1" }],
                Company = Fixture.GetCompanyWithDialer(),
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample } },
                            new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call { State = CallState.ToBeDeleted } }
                        ],
                        
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var interviewerId = context.Persons["P1"].Id;
            var interview = context.Interviews["S1.I1"];
            var dialer = context.Dialers["D1"];
            long campaignId = Convert.ToInt64(survey.ProjectId.Substring(1)); 
            
            var user = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseMonitor], context);
            var service = new TestManagementService(context.Company.Id);
            try
            {
                using (Fixture.CreateScope(user))
                {
                    await Fixture.CreatePersonDeferredMonitoring(
                        context.Company.Id, interviewerId, survey.SurveyId, interview.Id);
                    await _bbccQueries.EmulateBBCCLogin(
                        interviewerId, context.Company.Id, true, dialer.Id, survey.SurveyId, interview.Id);
                    await service.Telephony_Login(
                        dialer.Id, campaignId, interviewerId.ToString(), "", 
                        AgentType.LiveAgent, "", "", false, true );
                }

                var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
                using (Fixture.CreateScope(supervisorApiReadContext))
                {
                    var response = await Fixture.TrustedInterviewsClient.StartVoiceRecording(survey.ProjectId, interview.Id,
                        context.Company.Id, "l1");
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                    
                    response = await Fixture.TrustedInterviewsClient.StopVoiceRecording(survey.ProjectId, interview.Id,
                        context.Company.Id, "Both");
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                }
            }
            finally
            {
                using var scope = Fixture.CreateScope(user);
                await service.Telephony_Logout(dialer.Id, campaignId, false, interviewerId.ToString());
            }
        }
    }
}
