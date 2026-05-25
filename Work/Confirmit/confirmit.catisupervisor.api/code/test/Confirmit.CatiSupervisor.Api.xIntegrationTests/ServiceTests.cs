using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using Call = Confirmit.NetCore.Cati.TestFramework.Data.Call;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class ServiceTests : IntegrationTestBase<ServicesFixture>, IClassFixture<ServicesFixture>
    {
        private static readonly SharedSurvey TestSurvey = new();
        private static readonly SharedSurvey TestSurvey2 = new();
        private static readonly SharedSurvey TestSurveyBL = new()
            { Name = "Long name of test survey to test that comment in blacklist is correct" };
        
        public ServiceTests(ServicesFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetTemplateById_TrustedScope_Success()
        {
            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var template = await Fixture.ServiceClient.GetTemplateById(1, Fixture.TestCompanyId);
                Assert.NotNull(template.Content);
            }
        }

        [Fact]
        public async Task GetSystemTemplate_TrustedScope_Success()
        {
            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var template = await Fixture.ServiceClient.GetSystemTemplate(Fixture.TestCompanyId);
                Assert.NotNull(template.Content);
            }
        }

        [Fact]
        public async Task GetSystemTemplate_UserScope_Forbidden()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var result = await Fixture.ServiceClient.GetSystemTemplate(Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
            }
        }

        [Fact]
        public async Task GetSystemTemplate_TrustedScope_WithoutCompanyId_Error()
        {
            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var result = await Fixture.ServiceClient.GetSystemTemplate();
                Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            }
        }

        [Fact]
        public async Task AddNumberToBlackList_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyBL)
                    {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview
                            {
                                Tag = "S1.I1", TelephoneNumber = "1123"
                            }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var interview = context.Interviews["S1.I1"];
            
            List<string> blackNumbers;
            using (Fixture.CreateScope(Fixture.User))
            {
                var dbContext = CatiDatabaseContextFactory.Create(Fixture.TestCompanyId);
                blackNumbers = dbContext.BvTelephoneBlacklist.ToList().Select(x => x.TelephoneNumber).ToList();
            }

            int notExistedNumber1 = 1000000;
            while (blackNumbers.Contains(notExistedNumber1.ToString()))
            {
                notExistedNumber1++;
            }

            int notExistedNumber2 = notExistedNumber1 + 1;
            while (blackNumbers.Contains(notExistedNumber2.ToString()))
            {
                notExistedNumber2++;
            }
            
            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var response = await Fixture.ServiceClient.AddNumberToBlackList(Fixture.TestCompanyId,
                    "ig_" + notExistedNumber1 + "_nore", survey.ProjectId, interview.Id);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                
                response = await Fixture.ServiceClient.AddNumberToBlackList(Fixture.TestCompanyId,
                    notExistedNumber2.ToString(), null, 0);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
            
            DateTime now = DateTime.UtcNow;
            using (Fixture.CreateScope(Fixture.User))
            {
                var dbContext = CatiDatabaseContextFactory.Create(Fixture.TestCompanyId);
                var blackNumber1 = dbContext.BvTelephoneBlacklist.ToList()
                    .SingleOrDefault(x => x.TelephoneNumber == notExistedNumber1.ToString());
                Assert.NotNull(blackNumber1);
                Assert.Equal($"Added from {survey.ProjectId} Long name of test survey to test that comment [{interview.Id}]", blackNumber1.Comment);
                Assert.True((blackNumber1.Timestamp - now).Milliseconds < 1000);
                
                var blackNumber2 = dbContext.BvTelephoneBlacklist.ToList()
                    .SingleOrDefault(x => x.TelephoneNumber == notExistedNumber2.ToString());
                Assert.NotNull(blackNumber2);
                Assert.Equal($"Added from   [0]", blackNumber2.Comment);
            }
        }

        [Fact]
        public async Task GetInterviews_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey)
                    {
                        Tag = "S1",
                        Assigns = "P1",
                        Interviews =
                        [
                            new Interview
                            {
                                Tag = "S1.I0", RespondentName = "test2Name222", Data = "q1=1,q2=1", TelephoneNumber = "112321",
                                ITS = 13, Call = new Call { State = CallState.ToBeDeleted }
                            },
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "testName1", Data = "q1=1", TelephoneNumber = "1123",
                                ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "testName22", Data = "q1=1,q2=1",
                                TelephoneNumber = "112321", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I3", RespondentName = "testName2", Data = "q1=1,q2=2",
                                TelephoneNumber = "112321", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I4", RespondentName = "NewResp1", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654321", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I5", RespondentName = "NewResp2", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654322", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I6", RespondentName = "NewResp3", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654323", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I7", RespondentName = "NewResp4", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654324", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I8", RespondentName = "NewResp5", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654325", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I9", RespondentName = "NewResp6", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654326", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S1.I10", RespondentName = "NewResp7", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654327", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            }
                        ],
                        Questions =
                        [
                            new SingleQuestion
                                { Name = "q1", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q1", },
                            new SingleQuestion
                                { Name = "q2", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q2" }
                        ],
                    },
                    new Survey(TestSurvey2)
                    {
                        Tag = "S2",
                        Assigns = "P1",
                        Interviews =
                        [
                            new Interview
                            {
                                Tag = "S2.I0", RespondentName = "test2Name222", Data = "q1=1,q2=2", TelephoneNumber = "2112321",
                                ITS = 13, Call = new Call { State = CallState.ToBeDeleted }
                            },
                            new Interview
                            {
                                Tag = "S2.I1", RespondentName = "test2Name1", Data = "q1=1", TelephoneNumber = "21123",
                                ITS = 13, Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I2", RespondentName = "test2Name22", Data = "q1=1,q2=1",
                                TelephoneNumber = "2112321", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I3", RespondentName = "test2Name2", Data = "q1=1,q2=2",
                                TelephoneNumber = "2112321", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I4", RespondentName = "NewResp8", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654328", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I5", RespondentName = "NewResp9", Data = "q1=1,q2=2",
                                TelephoneNumber = "987654329", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I6", RespondentName = "NewResp10", Data = "q1=1,q2=2",
                                TelephoneNumber = "9876543210", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            },
                            new Interview
                            {
                                Tag = "S2.I7", RespondentName = "NewResp11", Data = "q1=1,q2=2",
                                TelephoneNumber = "9876543211", ITS = 13,
                                Call = new Call { State = CallState.ToBeAddedFromSample }
                            }
                        ],
                        Questions =
                        [
                            new SingleQuestion
                                { Name = "q1", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q1", },
                            new SingleQuestion
                                { Name = "q2", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q2" }
                        ],
                    }
                ],
                Persons =
                [
                    new Person
                    {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var survey1 = context.Surveys["S1"];
            var survey2 = context.Surveys["S2"];
            var interviewI2 = context.Interviews["S1.I2"];
            var interviewI3 = context.Interviews["S1.I3"];
            var interviewI22 = context.Interviews["S2.I2"];
            var person = context.Persons["P1"];

            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                // Get several interviews by telephony number and respondent name
                var response = await Fixture.ServiceClient.GetInterviews(
                    context.Company.Id,
                    person.Id,
                    interviewI3.Data.TelephoneNumber,
                    interviewI3.Data.RespondentName,
                    "",
                    [survey1.ProjectId]);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var catiInterviews = response.Content;
                Assert.NotNull(catiInterviews);
                Assert.Equal(2, catiInterviews.Length);
                Assert.Contains(catiInterviews, x => x.RespondentName == interviewI2.Data.RespondentName);
                Assert.Contains(catiInterviews, x => x.RespondentName == interviewI3.Data.RespondentName);

                // Get interviews from several surveys by telephony number and respondent name
                // All 7 from the first survey and last 3 from the second one
                // The fourth interview from the second survey is skipped, because it is an extra one (5 * survey count)
                response = await Fixture.ServiceClient.GetInterviews(
                    context.Company.Id,
                    person.Id,
                    "987",
                    "NewResp",
                    "",
                    [survey1.ProjectId, survey2.ProjectId]);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                catiInterviews = response.Content;
                Assert.NotNull(catiInterviews);
                
                int count = 0;
                for (int i = 1; i <= 11; i++)
                {
                    if (catiInterviews.Any(x => x.TelephoneNumber == "98765432" + i))
                    {
                        count++;
                    }
                }
                Assert.Equal(count, catiInterviews.Length);
                
                // Get one interview by respondent name and filter
                response = await Fixture.ServiceClient.GetInterviews(
                    context.Company.Id,
                    person.Id,
                    "",
                    interviewI3.Data.RespondentName,
                    "q1=1 AND q2=2",
                    [survey1.ProjectId]);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                catiInterviews = response.Content;
                Assert.NotNull(catiInterviews);
                Assert.Single(catiInterviews);
                Assert.Equal(interviewI3.Data.RespondentName, catiInterviews[0].RespondentName);

                // Get several interviews by filter from several surveys
                response = await Fixture.ServiceClient.GetInterviews(
                    context.Company.Id,
                    person.Id,
                    "",
                    "test",
                    "q2=1",
                    [survey1.ProjectId, survey2.ProjectId]);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                catiInterviews = response.Content;
                Assert.NotNull(catiInterviews);
                Assert.Equal(2, catiInterviews.Length);
                Assert.Contains(catiInterviews, x => x.RespondentName == interviewI2.Data.RespondentName);
                Assert.Contains(catiInterviews, x => x.RespondentName == interviewI22.Data.RespondentName);
            }
        }
    }
}
