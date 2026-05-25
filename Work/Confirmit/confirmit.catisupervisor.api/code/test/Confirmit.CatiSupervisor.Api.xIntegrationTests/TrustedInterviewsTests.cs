using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Newtonsoft.Json;
using xRetry.v3;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class TrustedInterviewsTests : IntegrationTestBase<ServicesFixture>, IClassFixture<ServicesFixture>
    {
        private static readonly SharedSurvey TestSurvey = new();
        private readonly BBCCQueries _bbccQueries = new();
        private readonly CallHistoryQueries _historyQueries = new();
        
        public TrustedInterviewsTests(ServicesFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task CallToTrustedInterviews_UserScope_Forbidden()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var result = await Fixture.TrustedInterviewsClient.GetInterview("p12321", 1, Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
            }
        }

        [RetryFact]
        public async Task CallToTrustedInterviews_TrustedScope_WithoutCompanyId_Error()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample } },
                            new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call()  }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);
            
            var survey = context.Surveys["S1"];
            var interviewI2 = context.Interviews["S1.I2"];
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var result = await Fixture.TrustedInterviewsClient.GetInterview(survey.ProjectId, interviewI2.Id);
                Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            }
        }
        
        [Fact]
        public async Task GetInterview_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample } },
                            new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call() }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);
            
            var survey = context.Surveys["S1"];
            var interviewI2 = context.Interviews["S1.I2"];
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var result = await Fixture.TrustedInterviewsClient.GetInterview(survey.ProjectId, interviewI2.Id, context.Company.Id);
                var interview = result.Content;
                Assert.NotNull(interview);
                Assert.Equal(interviewI2.Id, interview.Id);
            }
        }
        
        [Fact]
        public async Task TrustedScope_CompletedInterview_GetInterviewDialingAttempts()
        {
            var context = await new TestData {
                Surveys = [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews = [
                            new Interview { Tag = "S1.I2", RespondentName = "testName2", TelephoneNumber = "112321", ITS = 13, Call = new Call() }
                        ]
                    }
                ],
                Persons = [
                    new Person {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);
            var surveyId = context.Surveys["S1"].SurveyId;
            var personId = context.Persons["P1"].Id;
            var survey = context.Surveys["S1"];
            var interviewId = context.Interviews["S1.I2"].Id;
            var interviewEnd = DateTime.UtcNow.RoundToSeconds();
            var interviewStart = interviewEnd.AddMinutes(-10);

            var callOutcomeMetadata = new Dictionary<string, string>() {
                { "connection_quality", "Mid" },
                { "sound_delay" , "100ms" }
            };
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {

                await _historyQueries.Add(context.Company.Id, surveyId, interviewId, personId, interviewStart, 10, "88005553535", Confirmit.NetCore.Cati.Framework.Common.CallOutcome.Completed,
                    dialHistories: new List<BvDialHistory>() {
                        new BvDialHistory() {
                            StartTime = interviewStart.AddMinutes(1),
                            FinishTime = interviewStart.AddMinutes(5),
                            DialerCallOutcome = 0,
                            RingTime = 12,
                            DialerCallerId = "dialer546",
                            RespondentTelephoneNumber = "112321",
                            JsonCallOutcomeMetadata = JsonConvert.SerializeObject(callOutcomeMetadata)
                        }
                    });
                var dialingAttempts = (await Fixture.TrustedInterviewsClient.GetInterviewDialingAttempts(survey.ProjectId, interviewId, context.Company.Id)).ToArray();
                Assert.Single(dialingAttempts);
                var dialingAttempt = dialingAttempts[0];

                Assert.Equal(interviewStart.AddMinutes(1), dialingAttempt.StartTime);
                Assert.Equal(interviewStart.AddMinutes(5), dialingAttempt.FinishTime);
                Assert.Equal(12, dialingAttempt.RingTime);
                Assert.Equal("dialer546", dialingAttempt.DialerCallerId);
                Assert.Equal(0, dialingAttempt.DialerCallOutcome);
                Assert.Equal(2, dialingAttempt.CallOutcomeMetadata.Count());
                Assert.Equal("112321", dialingAttempt.TelephoneNumber);
                Assert.Equal("Mid", dialingAttempt.CallOutcomeMetadata["connection_quality"]);
                Assert.Equal("100ms", dialingAttempt.CallOutcomeMetadata["sound_delay"]);
            }
        }

        [Fact]
        public async Task TrustedScope_ActiveInterview_GetInterviewDialingAttempts()
        {
            var context = await new TestData {
                Surveys = [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews = [
                            new Interview { Tag = "S1.I2", RespondentName = "testName2", TelephoneNumber = "112321", ITS = 16, Call = new Call() }
                        ]
                    }
                ],
                Persons = [
                    new Person {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var interviewId = context.Interviews["S1.I2"].Id;
            var surveyId = context.Surveys["S1"].SurveyId;
            var personId = context.Persons["P1"].Id;
            var activeDialStart = DateTime.UtcNow;
            await _bbccQueries.EmulateBBCCLogin(personId, context.Company.Id, surveySid: surveyId, interviewId: interviewId, taskContext: new TaskContext() {
                ActiveDialId = 1,
                ActiveDialCallOutcome = 0,
                ActiveDialCallOutcomeMetadata = new() {
                    { "connection_quality", "Ok" },
                    { "delay", "10 ms" },
                },
                ActiveDialStart = activeDialStart,
                ActiveDialRingTime = 16,
                ActiveDialDialerCallerId = "dialer132",
                ActiveDialTelephoneNumber = "11232122",
                DialHistories = new List<TaskDialHistory> {
                    new TaskDialHistory() {
                        DialId = 2,
                        StartTime = activeDialStart.AddMinutes(-5),
                        FinishTime = activeDialStart.AddMinutes(-4),
                        RingTime = 60,
                        DialerCallerId = "dialer145",
                        DialerCallOutcome = CallOutcome.Busy,
                        CallOutcomeMetadata = new() {
                            { "connection_quality", "Bad" },
                            { "delay", "1000 ms" },
                        },
                        TelephoneNumber = "112321"
                    }
                }
            });

            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var dialingAttempts = (await Fixture.TrustedInterviewsClient.GetInterviewDialingAttempts(survey.ProjectId, interviewId, context.Company.Id)).ToArray();

                Assert.Equal(2, dialingAttempts.Count());
                var activeDial = dialingAttempts[1];
                var previousDial = dialingAttempts[0];

                Assert.Equal(1, activeDial.DialId);
                Assert.Equal(activeDialStart, activeDial.StartTime);
                Assert.Null(activeDial.FinishTime);
                Assert.Equal(16, activeDial.RingTime);
                Assert.Equal("dialer132", activeDial.DialerCallerId);
                Assert.Equal(0, activeDial.DialerCallOutcome);
                Assert.Equal(2, activeDial.CallOutcomeMetadata.Count());
                Assert.Equal("Ok", activeDial.CallOutcomeMetadata["connection_quality"]);
                Assert.Equal("10 ms", activeDial.CallOutcomeMetadata["delay"]);
                Assert.Equal("11232122", activeDial.TelephoneNumber);

                Assert.Equal(2, previousDial.DialId);
                Assert.Equal(activeDialStart.AddMinutes(-5), previousDial.StartTime);
                Assert.Equal(activeDialStart.AddMinutes(-4), previousDial.FinishTime);
                Assert.Equal(60, previousDial.RingTime);
                Assert.Equal("dialer145", previousDial.DialerCallerId);
                Assert.Equal((int?)CallOutcome.Busy, previousDial.DialerCallOutcome);
                Assert.Equal(2, previousDial.CallOutcomeMetadata.Count());
                Assert.Equal("Bad", previousDial.CallOutcomeMetadata["connection_quality"]);
                Assert.Equal("1000 ms", previousDial.CallOutcomeMetadata["delay"]);
                Assert.Equal("112321", previousDial.TelephoneNumber);
            }
        }

        [Fact]
        public async Task AddInterview_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample } },
                            new Interview { Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="112321", ITS = 13, Call = new Call() }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);
            
            var survey = context.Surveys["S1"];
            var interviewI2 = context.Interviews["S1.I2"];
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var response = await Fixture.TrustedInterviewsClient.AddInterview(survey.ProjectId, interviewI2.Id,  context.Company.Id, 13);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact]
        public async Task SendProductivityReportData_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1919293", ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample } }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);
            
            var survey = context.Surveys["S1"];
            var interview = context.Interviews["S1.I1"];
            var interviewerId = context.Persons["P1"].Id;
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var response = await Fixture.TrustedInterviewsClient.SendProductivityReportData(
                    context.Company.Id, survey.ProjectId,  interviewerId, interview.Id,  
                    "screened", 0, DateTime.UtcNow, interview.Data.RespondentName, 
                    interview.Data.TelephoneNumber + "01", 0);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                
                var bvHistory = await Fixture.GetHistoryRecord(context.Company.Id, survey.SurveyId,  interviewerId, interview.Id);
                Assert.NotNull(bvHistory);
                Assert.Equal(interview.Data.TelephoneNumber + "01", bvHistory.TelephoneNumber);
                Assert.Equal(14, Convert.ToInt32(bvHistory.Its)); // screened status has code 14
            }
        }
    }
}
