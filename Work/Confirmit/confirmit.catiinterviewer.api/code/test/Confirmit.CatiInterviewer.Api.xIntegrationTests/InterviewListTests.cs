using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using xRetry;
using xRetry.v3;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class InterviewListTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        private readonly SharedSurvey _survey1 = new ();
        
        public InterviewListTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetSurveyInterviews_PersonWithAllCallsAssignment_SurveyWith2Interviews_ReturnInterviews()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                                Data = "testQuestion=1"
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "TestRespondent2", TelephoneNumber = "456",
                                Data = "testQuestion=2"
                            },
                        },
                        Questions =
                        [
                            new SingleQuestion
                            {
                                Name = "testQuestion",
                                Precodes = "1,2"
                            },
                            new OpenTextQuestion
                            {
                                Name = "RespondentName"
                            },
                            new OpenTextQuestion
                            {
                                Name = "TelephoneNumber"
                            }
                        ],
                        SearchableFields = "testQuestion,RespondentName,TelephoneNumber"
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual},
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();
                var firstInterview = context.Interviews["S1.I1"];
                var secondInterview = context.Interviews["S1.I2"];

                //get all interviews without filters and check it
                var survey = context.Surveys["S1"];
                var interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;
                var interviewsData = interviewList.InterviewsData;

                Assert.Equal(5, interviewList.Columns.Count);
                Assert.Equal(2, interviewsData.Count);

                var rowToCheck = interviewsData.Single(x => x.ContainsValue(firstInterview.Data.RespondentName));
                AssertDataRow(firstInterview, rowToCheck);

                rowToCheck = interviewsData.Single(x => x.ContainsValue(secondInterview.Data.RespondentName));
                AssertDataRow(secondInterview, rowToCheck);

                //get interview with filter on default column
                var parameters = new Dictionary<string, string>
                {
                    { "RespondentName","TestRespondent2"}
                };
                //check interviews count
                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Single(interviewsData);
                rowToCheck = interviewsData[0];

                Assert.Equal(5, interviewList.Columns.Count);
                Assert.Equal(5, rowToCheck.Count);

                AssertDataRow(secondInterview, rowToCheck);

                //get interview with filter on replicated question
                parameters = new Dictionary<string, string>
                {
                    { "testQuestion","2"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Single(interviewsData);
                rowToCheck = interviewsData[0];
                AssertDataRow(secondInterview, rowToCheck);

                //get interview with filter on replicated question with wrong parameter type
                parameters = new Dictionary<string, string>
                {
                    { "testQuestion","test"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Empty(interviewsData);

                //get interview with filter on interview id with correct interview id value
                parameters = new Dictionary<string, string>
                {
                    { "InterviewID","2"}
                };
                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Single(interviewsData);
                rowToCheck = interviewsData[0];
                AssertDataRow(secondInterview, rowToCheck);

                //get interview with filter on interview id with incorrect interview id value
                parameters = new Dictionary<string, string>
                {
                    { "InterviewID","2a"}
                };
                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Empty(interviewsData);
            }
        }
        
        [Fact]
        public async Task GetSurveyInterviews_VerifyOrderOfFields_OrderIsCorrect()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                                Data = "testQuestion=1"
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "TestRespondent2", TelephoneNumber = "456",
                                Data = "testQuestion=2"
                            },
                        },
                        Questions = 
                        [
                            new SingleQuestion
                            {
                                Name = "testQuestion",
                                Precodes = "1,2"
                            },
                            new OpenTextQuestion
                            {
                                Name = "RespondentName"
                            },
                            new OpenTextQuestion
                            {
                                Name = "TelephoneNumber"
                            }
                        ],
                        SearchableFields = "testQuestion,RespondentName,TelephoneNumber"
                    }
                },
                Persons =
                [
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual}
                ]
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();
                
                var survey = context.Surveys["S1"];
                var interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.True(interviewList.Columns.SequenceEqual(new[] { "InterviewID", "RespondentName", "TelephoneNumber", "ITSName", "testQuestion" }));
                
                var queries = scope.GetService<DataBaseQueries>();
                await queries.SetOrderNumberForInterviewerSearchableFieldAsync(context.Company.Id, survey.SurveyId, "testQuestion", 0);
                await queries.SetOrderNumberForInterviewerSearchableFieldAsync(context.Company.Id, survey.SurveyId, "RespondentName", 4);
                await queries.SetOrderNumberForInterviewerSearchableFieldAsync(context.Company.Id, survey.SurveyId, "TelephoneNumber", 3);
                await queries.SetOrderNumberForInterviewerSearchableFieldAsync(context.Company.Id, survey.SurveyId, "ITSName", 2);
                
                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.True(interviewList.Columns.SequenceEqual(new[] { "InterviewID", "testQuestion", "ITSName", "TelephoneNumber", "RespondentName" }));
            }
        }
        
        [Fact]
        public async Task GetSurveyInterviews_GetBvTask_BvTaskUpdatedCorrectly()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                                Data = "testQuestion=1"
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "TestRespondent2", TelephoneNumber = "456",
                                Data = "testQuestion=2"
                            },
                        }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1"
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual},
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();
                
                var survey1 = context.Surveys["S1"];
                var survey2 = context.Surveys["S2"];
                
                await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey1.ProjectId, new Dictionary<string, string>());
                var task = await scope.GetService<DataBaseQueries>().TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
                Assert.Equal(task.SurveySID, survey1.SurveyId);
                
                await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey2.ProjectId, new Dictionary<string, string>());
                task = await scope.GetService<DataBaseQueries>().TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
                Assert.Equal(task.SurveySID, survey2.SurveyId);
            }
        }

        [Fact]
        public async Task GetSurveyInterviews_SurveyWithTypedRespondentData_BackgroundSingleQuestionsWithIntegerAndStringPrecodes_FilterByReplicatedQuestions()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews =
                        [
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                                Data = "testQuestionInteger=1,testQuestionString=a"
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "TestRespondent2", TelephoneNumber = "456",
                                Data = "testQuestionInteger=2,testQuestionString=b"
                            }
                        ],
                        Questions =
                        [
                            new SingleQuestion
                            {
                                Name = "testQuestionInteger",
                                Precodes = "1,2"
                            },
                            new SingleQuestion
                            {
                                Name = "testQuestionString",
                                Precodes = "a,b"
                            }
                        ],
                        SearchableFields = "testQuestionInteger,testQuestionString",
                        UseTypedRespondentData = true
                    }
                ],
                Persons =
                [
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual}
                ]
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();
                var firstInterview = context.Interviews["S1.I1"];
                var secondInterview = context.Interviews["S1.I2"];

                //get all interviews without filters and check it
                var survey = context.Surveys["S1"];
                var interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;
                var interviewsData = interviewList.InterviewsData;

                Assert.Equal(6, interviewList.Columns.Count);
                Assert.Equal(2, interviewsData.Count);

                var rowToCheck = interviewsData.Single(x => x.ContainsValue(firstInterview.Data.RespondentName));
                AssertDataRow(firstInterview, rowToCheck);

                rowToCheck = interviewsData.Single(x => x.ContainsValue(secondInterview.Data.RespondentName));
                AssertDataRow(secondInterview, rowToCheck);

                //get interviews with filter on replicated question with integer precodes with int parameter
                var parameters = new Dictionary<string, string>
                {
                    { "testQuestionInteger","2"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Single(interviewsData);
                rowToCheck = interviewsData[0];
                AssertDataRow(secondInterview, rowToCheck);

                //get interviews with filter on replicated question with integer precodes with string parameter
                parameters = new Dictionary<string, string>
                {
                    { "testQuestionInteger","test"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Empty(interviewsData);


                //get interviews with filter on replicated question with string precodes with int parameter
                parameters = new Dictionary<string, string>
                {
                    { "testQuestionString","2"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Empty(interviewsData);

                //get interviews with filter on replicated question with string precodes with string parameter
                parameters = new Dictionary<string, string>
                {
                    { "testQuestionString","a"}
                };

                interviewList = (await iInterviewerApi.WaitAsync().GetSurveyInterviewsAsync(survey.ProjectId, parameters)).Content;
                interviewsData = interviewList.InterviewsData;
                Assert.Single(interviewsData);
                rowToCheck = interviewsData[0];
                AssertDataRow(firstInterview, rowToCheck);
            }
        }

        [Fact]
        public async Task GetSurveyInterviews_PersonWithAssignedCallsOnlyMode_ReturnsInterviewsFromAssignmentSurvey()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", ITS = (int) Its.FreshSample
                            },
                            new Interview
                            {
                                Tag = "S1.I2", ITS = (int) Its.FreshSample
                            },
                        }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual, AssignmentsListMode = AssignmentListMode.AssignedCallsOnly},
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();

                var survey = context.Surveys["S1"];
                var interviews = (await iInterviewerApi.WaitAsync()
                    .GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.Equal(2, interviews.InterviewsData.Count);
            }
        }
        
        [Fact]
        public async Task GetSurveyInterviews_InterviewWithInactiveTimezoneId_ReturnsInterviewsWithDefaultTimezoneId()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(_survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "99999"
                            },
                            new Interview
                            {
                                Tag = "S1.I1", ITS = (int) Its.FreshSample
                            },
                        }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual, AssignmentsListMode = AssignmentListMode.AssignedCallsOnly},
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();

                var survey = context.Surveys["S1"];
                var interviews = (await iInterviewerApi.WaitAsync()
                    .GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.Equal(2, interviews.InterviewsData.Count);
                Assert.Equal(interviews.InterviewsData[0].GetValueOrDefault("TimeToCall"), interviews.InterviewsData[1].GetValueOrDefault("TimeToCall"));
                Assert.Equal(interviews.InterviewsData[0].GetValueOrDefault("RespondentTime"), interviews.InterviewsData[1].GetValueOrDefault("RespondentTime"));
            }
        }

        [RetryTheory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public async Task GetSurveyInterviews_SetRandomizationAndOrderByPriority_CorrectOrderExpected(bool orderByPriorityEnabled, bool randomizationEnabled)
        {
            var context = await new TestData {
                SystemSettings = new Dictionary<string, object>() {
                    { "Console.OrderInterviewsByPriority", orderByPriorityEnabled },
                    { "Console.EnableInterviewsRandomization", randomizationEnabled },
                },
                Surveys = new[] {
                    new Survey(_survey1) {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {
                            new Interview {
                                Tag = "S1.I1", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I2", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 20
                                }
                            },
                            new Interview {
                                Tag = "S1.I3", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 20
                                }
                            },
                            new Interview {
                                Tag = "S1.I4", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I5", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I6", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I7", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I8", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I9", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            },
                            new Interview {
                                Tag = "S1.I10", ITS = (int)Its.FreshSample,
                                Call = new Call() {
                                    Priority = 10
                                }
                            }
                        }
                    }
                },
                Persons = new[] {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual, AssignmentsListMode = AssignmentListMode.AssignedCallsOnly },
                }
            }.CreateAsync(Fixture);

            var interviewsWithHighPriority = new[] { context.Interviews["S1.I2"].Id, context.Interviews["S1.I3"].Id };
            var interviewsWithLowPriority = new[] {
                context.Interviews["S1.I1"].Id, context.Interviews["S1.I4"].Id, context.Interviews["S1.I5"].Id,
                context.Interviews["S1.I6"].Id, context.Interviews["S1.I7"].Id, context.Interviews["S1.I8"].Id,
                context.Interviews["S1.I9"].Id, context.Interviews["S1.I10"].Id
            };
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();
                var survey = context.Surveys["S1"];

                var interviews1 = (await iInterviewerApi.WaitAsync()
                    .GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.Equal(10, interviews1.InterviewsData.Count);
                var priorityOrder = new [] {
                    interviewsWithHighPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[0]["InterviewID"])),
                    interviewsWithHighPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[1]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[2]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[3]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[4]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[5]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[6]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[7]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[8]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews1.InterviewsData[9]["InterviewID"])),
                };
                if (orderByPriorityEnabled || randomizationEnabled)
                    Assert.Equal(orderByPriorityEnabled, priorityOrder.All(x => x));

                var interviews2 = (await iInterviewerApi.WaitAsync()
                    .GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.Equal(10, interviews2.InterviewsData.Count);
                priorityOrder = new bool[] {
                    interviewsWithHighPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[0]["InterviewID"])),
                    interviewsWithHighPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[1]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[2]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[3]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[4]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[5]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[6]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[7]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[8]["InterviewID"])),
                    interviewsWithLowPriority.Contains(Convert.ToInt32(interviews2.InterviewsData[9]["InterviewID"])),
                };
                if (orderByPriorityEnabled || randomizationEnabled)
                    Assert.Equal(orderByPriorityEnabled, priorityOrder.All(x => x));

                var idsEquality = new [] {
                    interviews2.InterviewsData[0]["InterviewID"].Equals(interviews1.InterviewsData[0]["InterviewID"]),
                    interviews2.InterviewsData[1]["InterviewID"].Equals(interviews1.InterviewsData[1]["InterviewID"]),
                    interviews2.InterviewsData[2]["InterviewID"].Equals(interviews1.InterviewsData[2]["InterviewID"]),
                    interviews2.InterviewsData[3]["InterviewID"].Equals(interviews1.InterviewsData[3]["InterviewID"]),
                    interviews2.InterviewsData[4]["InterviewID"].Equals(interviews1.InterviewsData[4]["InterviewID"]),
                    interviews2.InterviewsData[5]["InterviewID"].Equals(interviews1.InterviewsData[5]["InterviewID"]),
                    interviews2.InterviewsData[6]["InterviewID"].Equals(interviews1.InterviewsData[6]["InterviewID"]),
                    interviews2.InterviewsData[7]["InterviewID"].Equals(interviews1.InterviewsData[7]["InterviewID"]),
                    interviews2.InterviewsData[8]["InterviewID"].Equals(interviews1.InterviewsData[8]["InterviewID"]),
                    interviews2.InterviewsData[9]["InterviewID"].Equals(interviews1.InterviewsData[9]["InterviewID"]),
                };
                Assert.NotEqual(randomizationEnabled, idsEquality.All(x => x));
            }
        }
        
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task GetSurveyInterviews_ManualCallsInsideShiftOnly_OnlyCallsWithTimeInPastShown(bool manualCallsInsideShiftOnly)
        {
            var context = await new TestData
            {
                SystemSettings = new Dictionary<string, object>() {
                    { "Console.ManualCallsInsideShiftOnly", manualCallsInsideShiftOnly },
                },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", ITS = (int) Its.FreshSample
                            },
                            new Interview
                            {
                                Tag = "S1.I2", ITS = (int) Its.FreshSample, Call = new Call() {TimeInShift = DateTime.UtcNow.AddDays(1)}
                            },
                            new Interview
                            {
                                Tag = "S1.I2", ITS = (int) Its.FreshSample, Call = new Call() { TimeInShift = DateTime.UtcNow.AddDays(-1)}
                            },
                        }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual},
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var iInterviewerApi = scope.GetService<IInterviewerApi>();

                var survey = context.Surveys["S1"];
                var interviews = (await iInterviewerApi.WaitAsync()
                    .GetSurveyInterviewsAsync(survey.ProjectId, new Dictionary<string, string>())).Content;

                Assert.Equal(manualCallsInsideShiftOnly ? 2 : 3, interviews.InterviewsData.Count);
            }
        }

        private static void AssertDataRow(InterviewRef interview, Dictionary<string, object> dataRow)
        {
            Assert.Equal(interview.Data.RespondentName, dataRow["RespondentName"]);
            Assert.Equal((long)interview.Id, dataRow["InterviewID"]);
            Assert.Equal(interview.Data.TelephoneNumber, dataRow["TelephoneNumber"]);
            Assert.NotNull(dataRow["ITSName"]);
            Assert.Equal(((Its)interview.Data.ITS).ToString().ToLower(), dataRow["ITSName"].ToString()!.Replace(" ", "").ToLower());

            var questions = SplitQuestionsData(interview.Data.Data);

            foreach (var question in questions)
            {
                Assert.Equal(question.Value.ToString(), dataRow[question.Key].ToString());
            }
        }

        private static IEnumerable<KeyValuePair<string, object>> SplitQuestionsData(string data)
        {
            return data.Split(",", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Split("=", StringSplitOptions.RemoveEmptyEntries))
                .Select(x => new KeyValuePair<string, object>(x[0], x[1]));
        }
    }
}
