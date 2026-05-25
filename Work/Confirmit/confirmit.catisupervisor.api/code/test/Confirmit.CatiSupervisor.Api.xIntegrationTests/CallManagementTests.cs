using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.Rest.Resource;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class CallManagementTests
        : IntegrationTestBase<InterviewsFixture>,
            IClassFixture<InterviewsFixture>
    {
        private readonly InterviewerQueries _interviewerQueries;
        private readonly FiltersQueries _filtersQueries;
        private readonly DateTime _referenceTime = new DateTime(2023, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        public CallManagementTests(ITestOutputHelper outputHelper, InterviewsFixture fixture)
            : base(outputHelper, fixture)
        {
            _interviewerQueries = new InterviewerQueries();
            _filtersQueries = new FiltersQueries();
        }

        private static SharedSurvey Survey1 = new SharedSurvey();
        private static SharedSurvey Survey2 = new SharedSurvey();
        private static TestContext _context = null;
        private static IUserContext _user;
        private static IUserContext _adminUser;

        public async Task<TestContext> PrepareData(DateTime time)
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1)
                    {
                        Tag = "S1",
                         Questions =
                    [
                        new SingleQuestion() { Name = "q1", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q1" },
                        new SingleQuestion() { Name = "q2", ReplicateDataForMultimode = false, Precodes = "1,2", EntityId = "q2" },
                        new OpenTextQuestion() { Name = "q3", ReplicateDataForMultimode = true, EntityId = "q3" },
                        new NumericQuestion() { Name = "q4", ReplicateDataForMultimode = true, EntityId = "q4" }
                    ],
                        Interviews =
                        [
                            new Interview()
                            {
                                Tag = "S1.I1",
                                RespondentName = "testName1",
                                TelephoneNumber = "1123",
                                ITS = 13,
                                Data = "q1=2,q3=answer,q4=1",
                                Call = new Call() { State = CallState.DisabledByUser },
                            },
                            new Interview()
                            {
                                Tag = "S1.I2",
                                RespondentName = "testName2",
                                TelephoneNumber = "2123",
                                Data = "q1=1,q3=noanswer",
                                Call = new Call()
                                {
                                    State = CallState.Scheduled,
                                    Priority = 100,
                                    TimeInShift = time,
                                },
                            },
                            new Interview()
                            {
                                Tag = "S1.I3",
                                RespondentName = "testName3",
                                TelephoneNumber = "3123",
                                Data = "q1=1,q3=",
                                Call = new Call() { State = CallState.Scheduled, Priority = 10 },
                            },
                            new Interview()
                            {
                                Tag = "S1.I4",
                                RespondentName = "testName4",
                                TelephoneNumber = "4123",
                                ITS = 13,
                                Data = "q1=1,q3=rewsna",
                            },
                            new Interview()
                            {
                                Tag = "S1.I5",
                                RespondentName = "testName5",
                                TelephoneNumber = "5123",
                                ITS = 13,
                                Data = "q1=1,q3=",
                                Call = new Call() { State = CallState.Scheduled },
                            },
                        ],
                    },
                    new Survey(Survey2)
                    {
                        Tag = "S2",
                        Interviews =
                        [
                            new Interview()
                            {
                                Tag = "S2.I1",
                                RespondentName = "testName1",
                                TelephoneNumber = "1123",
                                ITS = 13,
                            },
                        ],
                    }
                ],
                Persons = [new Person() { Tag = "P1" }],
            }.CreateAsync(Fixture);

            await _interviewerQueries.AssignCallToInterviewer(
                context.Company.Id,
                context.Persons["P1"].Id,
                context.Surveys["S1"].SurveyId,
                context.Interviews["S1.I2"].Id
            );

            await Fixture.DisableCall(context.Company.Id,
                context.Surveys["S1"].SurveyId,
                context.Interviews["S1.I5"].Id);

            var apptTime = time.AddDays(1);
            var apptExp = time.AddDays(2);

            await Fixture.CreateAppointment(
                context.Company.Id,
                context.Surveys["S1"].SurveyId,
                context.Interviews["S1.I3"].Id,
                apptTime,
                apptExp
            );

            var lastCallTime = time.AddDays(-1);
            await Fixture.SetLastCall(
                context.Company.Id,
                context.Persons["P1"].Id,
                lastCallTime,
                context.Surveys["S1"].SurveyId,
                context.Interviews["S1.I3"].Id
            );

            _user = _user ?? await Fixture.CreateUserAsync(null, context, true);
            _adminUser = _adminUser ?? await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);

            await Fixture.AssignPermissions(
               context.Surveys["S1"].ProjectId,
               _user,
               AccessLevel.Read,
               context,
               SurveyObjectPermission.SuperviseCati
               );
            await Fixture.AssignPermissions(
               context.Surveys["S1"].ProjectId,
               _adminUser,
               AccessLevel.Read,
               context,
               SurveyObjectPermission.SuperviseCati
               );
            await Fixture.AssignPermissions(
               context.Surveys["S2"].ProjectId,
               _adminUser,
               AccessLevel.Read,
               context,
               SurveyObjectPermission.SuperviseCati
           );

            var projectId = context.Surveys["S1"].ProjectId;
            var questions = context.Surveys["S1"].Data.Questions.ToList();

            using (Fixture.CreateScope(_adminUser))
            {
                //turn on questions usage
                var updatedQuestions = questions.Select(x => new SearchableFieldForSelectionUpdateModel() { Name = x.Name, IsSelected = true }).ToList();
                await Fixture.SearchableFieldsService.Update(projectId, updatedQuestions.ToArray());
            }
            _context = context;
            return context;
        }

        [Fact]
        public async Task Filter_TimeFields_PredefinedSemanticFiltersWorkCorrectly()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var mode = QueryType.All;

            var CURRENT = new DateTime(2025, 9, 30, 12, 00, 00, DateTimeKind.Utc);
            var NOW = new DateTime(1899, 12, 30, 0, 0, 0, DateTimeKind.Utc);
            var NEVER = new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var filters = new Dictionary<string, (string odata, Func<dynamic, bool> condition)>
            {
                // TimeToCall
                ["TimeToCall is NOW"] = ($"timeToCall eq {NOW:O}", item => item.TimeToCall == null),
                ["TimeToCall is FUTURE"] = ($"timeToCall ge {CURRENT:O}", item => item.TimeToCall >= CURRENT),
                ["TimeToCall is PAST"] = ($"timeToCall le {CURRENT:O}", item => item.TimeToCall == null || item.TimeToCall <= CURRENT),

                // ExpireTime
                ["ExpireTime is NEVER"] = ($"expireTime ge {NEVER:O}", item => item.ExpireTime == null),
                ["ExpireTime is FUTURE"] = ($"expireTime ge {CURRENT:O} and expireTime lt {NEVER:O}", item => item.ExpireTime >= CURRENT && item.ExpireTime < NEVER),
                ["ExpireTime is PAST"] = ($"expireTime le {CURRENT:O}", item => item.ExpireTime <= CURRENT),

                // TimeOfLastCall
                ["LastCall is NONE"] = ($"timeOfLastCall eq {NOW:O}", item => item.TimeOfLastCall == null),

                // AppointmentTime
                ["Appointment is FUTURE"] = ($"appointmentTime ge {CURRENT.Date:O}", item => item.AppointmentTime >= CURRENT.Date),
                ["Appointment is PAST"] = ($"appointmentTime le {CURRENT.Date:O}", item => item.AppointmentTime <= CURRENT.Date),
                ["Appointment is ALL"] = ("appointmentTime ne null", item => item.AppointmentTime != null),
                ["Appointment is NONE"] = ("appointmentTime eq null", item => item.AppointmentTime == null),

                // AppointmentExpiration
                ["AppointmentExpiration is FUTURE"] = ($"appointmentExpiration ge {CURRENT:O}", item => item.AppointmentExpiration >= CURRENT),
                ["AppointmentExpiration is PAST"] = ($"appointmentExpiration le {CURRENT:O}", item => item.AppointmentExpiration <= CURRENT),
                ["AppointmentExpiration is NONE"] = ("appointmentExpiration eq null", item => item.AppointmentExpiration == null),
            };

            using (var scope = Fixture.CreateScope(_adminUser))
            {
                foreach (var (label, filter) in filters)
                {
                    var (odata, condition) = filter;

                    var result = await Fixture.InterviewsService.GetInterviewsOld(projectId, mode, 100, 1, "InterviewID", odata);

                    Assert.NotNull(result);

                    foreach (var item in result.Items)
                    {
                        Assert.True(condition(item), $"Filter '{label}' failed for InterviewID {item.InterviewId}");
                    }
                }
            }
        }

        [Fact]
        public async Task GetCalls_TimeFieldsValuesChangeCorrectly()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S2"].Data.ProjectId;
            var mode = QueryType.All;

            using (var scope = Fixture.CreateScope(_adminUser))
            {
                var interviewId = context.Interviews["S2.I1"].Id;

                var odataResult = await Fixture.InterviewsService.GetInterviewsOld(projectId, mode, 100, 1, "InterviewID", $"InterviewID eq {interviewId}");

                Assert.NotEqual(0, odataResult.TotalCount);

                var row = odataResult.Items.FirstOrDefault();

                Assert.Null(row.TimeToCall);
                Assert.Null(row.ExpireTime);
                Assert.Null(row.TimeOfLastCall);
                Assert.Null(row.AppointmentTime);
                Assert.Null(row.AppointmentExpiration);

                var expDate = _referenceTime.AddYears(20);
                var appDate = _referenceTime.AddYears(10);
                var appExpDate = appDate.AddDays(10);

                var lastCallDate = appDate.AddDays(-10);

                await Fixture.SetInterviewExpireTime(context.Company.Id, context.Surveys["S2"].SurveyId, row.InterviewId, expDate);
                await Fixture.CreateAppointment(context.Company.Id, context.Surveys["S2"].SurveyId, row.InterviewId, appDate, appExpDate);
                await Fixture.SetLastCall(context.Company.Id, context.Persons["P1"].Id, lastCallDate, context.Surveys["S2"].SurveyId, row.InterviewId); ;

                await Fixture.AssignCallToInterviewer(context.Company.Id, context.Persons["P1"].Id, context.Surveys["S2"].SurveyId, row.InterviewId);

                odataResult = await Fixture.InterviewsService.GetInterviewsOld(projectId, mode, 100, 1, "InterviewID", $"InterviewID eq {row.InterviewId}");

                Assert.NotEqual(0, odataResult.TotalCount);

                row = odataResult.Items.FirstOrDefault();

                Assert.Equal(expDate, row.ExpireTime);
                Assert.Equal(appDate, row.AppointmentTime);
                Assert.Equal(appExpDate, row.AppointmentExpiration);
                Assert.Equal(lastCallDate, row.TimeOfLastCall);
            }
        }

        [Fact]
        public async Task PiiDataHiddenForUserWithoutPermitions()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var mode = QueryType.All;

            using (var scope = Fixture.CreateScope(_adminUser))
            {
                var callCenter = await Fixture.CallCentersClient.GetCurrent();
                await Fixture.UpdateHidePiiAsync(context.Company.Id, callCenter.Id, true);

                try
                {
                    using (var s = Fixture.CreateScope(_user))
                    {

                        var odataResult = await Fixture.InterviewsService.GetInterviewsOld(projectId, mode, 100, 1);

                        Assert.NotEqual(0, odataResult.TotalCount);

                        foreach (var item in odataResult.Items)
                        {
                            Assert.Equal("***", item.RespondentName);
                            Assert.Equal("***", item.TelephoneNumber);
                        }
                    }
                }
                finally
                {
                    await Fixture.UpdateHidePiiAsync(context.Company.Id, callCenter.Id, false);
                }
            }
        }

        [Theory]
        [InlineData(QueryType.All)]
        [InlineData(QueryType.Scheduled)]
        [InlineData(QueryType.Suspended)]
        [InlineData(QueryType.AvailableNow)]
        public async Task GettingCallsForAllMode_CorrectDataExpected(QueryType mode)
        {
            await RunModeSpecificTests(mode);
        }

        private async Task RunModeSpecificTests(QueryType mode)
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;

            using (var scope = Fixture.CreateScope(_adminUser))
            {
                var testCases = GetTestCasesForMode(mode, context);
                var odataResult = new ResourceCollection<CallManagementInterviewsListItem>();

                for (var i = 0; i < 60; i++)
                {
                    odataResult = await Fixture.InterviewsService.GetInterviewsOld(projectId, mode, 100, 1);

                    if (testCases.ExpectedTotalCount != odataResult.TotalCount)
                    {
                        await Task.Delay(1000);// its needed to get all background scrduling processes ready
                        continue;
                    }
                    break;
                }

                Assert.Equal(testCases.ExpectedTotalCount, odataResult.TotalCount);

                if (testCases.ExpectedTotalCount > 0)
                {
                    foreach (var propertyTestCases in testCases.PropertyTests)
                    {
                        await CheckFilterOptions(projectId, mode, propertyTestCases);
                    }
                }
            }
        }

        public class ModeTestCases
        {
            public int ExpectedTotalCount { get; set; }
            public List<List<CheckFilterValue>> PropertyTests { get; set; } =
                new List<List<CheckFilterValue>>();

            public ModeTestCases WithExpectedTotalCount(int count)
            {
                ExpectedTotalCount = count;
                return this;
            }

            public ModeTestCases AddPropertyTest(List<CheckFilterValue> testCases)
            {
                PropertyTests.Add(testCases);
                return this;
            }

            public ModeTestCases AddPropertyTest(
                string propertyName,
                params (string op, object value, int expectedCount)[] tests
            )
            {
                var checkValues = new List<CheckFilterValue>();
                foreach (var test in tests)
                {
                    checkValues.Add(
                            new CheckFilterValue(
                                test.expectedCount,
                                new FilterValue(propertyName,
                                test.op,
                                test.value)
                            )
                        );
                }
                PropertyTests.Add(checkValues);
                return this;
            }

            public ModeTestCases AddMultyPropertyTest(
                int expectedCount,
                params (string propertyName, string op, object value)[] tests
            )
            {
                var filterValues = new List<FilterValue>();

                foreach (var test in tests)
                {
                    filterValues.Add(new FilterValue(test.propertyName,
                                test.op,
                                test.value));
                }

                var filter = new CheckFilterValue(
                                expectedCount,
                                filterValues.ToArray());

                var checkValues = new List<CheckFilterValue>
                {
                    filter
                };

                PropertyTests.Add(checkValues);
                return this;
            }
        }

        private ModeTestCases GetTestCasesForMode(QueryType mode, TestContext context)
        {
            switch (mode)
            {
                case QueryType.All:
                    return GetAllModeTestCases(context);
                case QueryType.Scheduled:
                    return GetScheduledModeTestCases(context);
                case QueryType.Suspended:
                    return GetSuspendedModeTestCases(context);
                case QueryType.AvailableNow:
                    return GetAvailableNowModeTestCases(context);
                case QueryType.SentToDialer:
                    return GetSentToDialerModeTestCases(context);
                case QueryType.HighPriorityCalls:
                    return GetHighPriorityCallsModeTestCases(context);
                default:
                    return new ModeTestCases().WithExpectedTotalCount(0);
            }
        }

        private ModeTestCases GetAllModeTestCases(TestContext context)
        {
            var interviewId = context.Interviews["S1.I2"].Id;
            var interviewerName = context.Persons["P1"].Data.Name;
            var NOW = new DateTime(1899, 12, 30, 0, 0, 0, DateTimeKind.Utc);

            return new ModeTestCases()
                .WithExpectedTotalCount(5)
                .AddPropertyTest(
                    "InterviewId",
                    ("eq", interviewId, 1),
                    ("ne", interviewId, 4),
                    ("gt", interviewId, 3),
                    ("ge", interviewId, 4),
                    ("lt", interviewId, 1),
                    ("le", interviewId, 2),
                    ("in", interviewId, 1))
                .AddPropertyTest(
                    "callState",
                    ("in", 1, 0),
                    ("not in", 1, 5)
                )
                .AddPropertyTest(
                    "telephoneNumber",
                    ("eq", "2123", 1),
                    ("contains", "123", 5),
                    ("startswith", "112", 1),
                    ("endsWith", "123", 5)
                )
                .AddPropertyTest(
                    "respondentName",
                    ("eq", "testName1", 1),
                    ("contains", "testName", 5),
                    ("startswith", "test", 5),
                    ("endsWith", "4", 1),
                    ("endsWith", "testName", 0)
                )
                .AddPropertyTest(
                    "dialTypeId",
                    ("in", 1, 0),
                    ("not in", 1, 5)
                )
                .AddPropertyTest(
                    "lastInterviewerName",
                    ("eq", interviewerName, 1),
                    ("contains", interviewerName, 1),
                    ("startswith", interviewerName, 1),
                    ("endsWith", interviewerName, 1)
                )
                .AddPropertyTest(
                    "extendedStatusId",
                    ("in", "13, 16", 5),
                    ("not in", "13", 2)
                )
                .AddPropertyTest(
                    "priority",
                    ("eq", 1, 2),
                    ("ne", 1, 2),
                    ("gt", 1, 2),
                    ("ge", 1, 4),
                    ("lt", 10, 2),
                    ("le", 10, 3),
                    ("in", "10, 100", 2)
                )
                .AddPropertyTest(
                    "callState",
                    ("eq", 3, 1),
                    ("ne", 3, 3),
                    ("in", "3, 2", 4),
                    ("not in", "3", 4)
                )
                .AddPropertyTest(
                    "cast(confirmitVariables/q1, Edm.Int32)",
                    ("eq", 2, 1),
                    ("ne", 2, 4),
                    ("gt", 1, 1),
                    ("ge", 1, 5),
                    ("lt", 2, 4),
                    ("le", 1, 4),
                    ("in", "1", 4)
                )
                .AddPropertyTest(
                    "confirmitVariables/q3",
                    ("eq", "answer", 1),
                    ("contains", "answer", 2),
                    ("startswith", "no", 1),
                    ("endsWith", "sna", 1)
                 )
                .AddMultyPropertyTest(
                     1,
                     ("confirmitVariables/q3", "eq", "answer"),
                     ("cast(confirmitVariables/q1, Edm.Int32)", "eq", 2)
                 )
                .AddMultyPropertyTest(
                     1,
                     ("timeToCall", "eq", NOW),
                     ("extendedStatusId", "in", "16")
                 )
                .AddPropertyTest(
                     "cast(confirmitVariables/q4, Edm.Int32)",
                     ("eq", 1, 1),
                     ("ne", 1, 4),
                     ("gt", 1, 0),
                     ("ge", 1, 1),
                     ("lt", 1, 4),
                     ("le", 1, 5),
                     ("in", "1", 1)
                );
        }

        private ModeTestCases GetScheduledModeTestCases(TestContext context)
        {
            var interviewId = context.Interviews["S1.I2"].Id;
            var personName = context.Persons["P1"].Data.Name;

            return new ModeTestCases()
                .WithExpectedTotalCount(4)
                .AddPropertyTest("InterviewId", ("eq", interviewId, 1), ("ne", interviewId, 3))
                .AddPropertyTest(
                    "telephoneNumber",
                    ("eq", "2123", 1),
                    ("contains", "123", 4),
                    ("startswith", "112", 1),
                    ("endsWith", "123", 4)
                )
                .AddPropertyTest(
                    "respondentName",
                    ("eq", "testName1", 1),
                    ("contains", "testName", 4),
                    ("startswith", "test", 4),
                    ("endsWith", "4", 1)
                )
                .AddPropertyTest(
                    "priority",
                    ("eq", 1, 2),
                    ("ne", 1, 2),
                    ("gt", 1, 2),
                    ("ge", 1, 4),
                    ("lt", 10, 2),
                    ("le", 10, 3),
                    ("in", "10, 100", 2)
                )
                .AddPropertyTest(
                    "extendedStatusId",
                    ("eq", 13, 2),
                    ("ne", 13, 2),
                    ("in", "13, 16", 4),
                    ("not in", "13", 2)
                )
                .AddPropertyTest(
                    "callState",
                    ("eq", 3, 1),
                    ("ne", 3, 3),
                    ("in", "3, 2", 4),
                    ("not in", "3", 3)
                )
                .AddPropertyTest(
                    "assignedResourceName",
                    ("eq", personName, 1),
                    ("contains", personName, 1),
                    ("startswith", personName, 1),
                    ("endsWith", personName, 1)
                );
        }

        private ModeTestCases GetSuspendedModeTestCases(TestContext context)
        {
            return new ModeTestCases().WithExpectedTotalCount(1);
        }

        private ModeTestCases GetAvailableNowModeTestCases(TestContext context)
        {
            return new ModeTestCases().WithExpectedTotalCount(3);
        }

        private ModeTestCases GetSentToDialerModeTestCases(TestContext context)
        {
            return new ModeTestCases().WithExpectedTotalCount(0);
        }

        private ModeTestCases GetHighPriorityCallsModeTestCases(TestContext context)
        {
            return new ModeTestCases().WithExpectedTotalCount(0);
        }

        [Fact]
        public async Task GetInterviews_WithAdvancedFilter_FiltersResultsByInterviewField()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var surveyId = context.Surveys["S1"].SurveyId;
            var companyId = context.Company.Id;

            var filterId = await _filtersQueries.AddFilter(companyId,
                $"phoneFilter{projectId}", "filter by phone", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = filterId,
                Table = (int)TableTypes.Interview,
                Column = "TelephoneNumber",
                Type = (int)VariableTypes.String,
                Sign = (int)FilterOperator.Equal,
                Value = "2123",
                IsNeedCast = false
            });

            using (Fixture.CreateScope(_adminUser))
            {
                var result = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, QueryType.All, 100, 1, "InterviewID", "true", filterId);

                Assert.Equal(1, result.TotalCount);
                Assert.Equal("2123", result.Items.First().TelephoneNumber);
            }
        }

        [Fact]
        public async Task GetInterviews_WithAdvancedFilter_FiltersByCallField()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var surveyId = context.Surveys["S1"].SurveyId;
            var companyId = context.Company.Id;

            var filterId = await _filtersQueries.AddFilter(companyId,
                $"priorityFilter{projectId}", "filter by priority", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = filterId,
                Table = (int)TableTypes.Call,
                Column = "Priority",
                Type = (int)VariableTypes.Integer,
                Sign = (int)FilterOperator.Equal,
                Value = "100",
                IsNeedCast = false
            });

            using (Fixture.CreateScope(_adminUser))
            {
                var result = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, QueryType.Scheduled, 100, 1, "InterviewID", "true", filterId);

                Assert.Equal(1, result.TotalCount);
                Assert.Equal(100, result.Items.First().Priority);
            }
        }

        [Fact]
        public async Task GetInterviews_AdvancedFilterCombinedWithQuickFilter_BothApplied()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var surveyId = context.Surveys["S1"].SurveyId;
            var companyId = context.Company.Id;

            var filterId = await _filtersQueries.AddFilter(companyId,
                $"priorityGeFilter{projectId}", "filter priority >= 1", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = filterId,
                Table = (int)TableTypes.Call,
                Column = "Priority",
                Type = (int)VariableTypes.Integer,
                Sign = (int)FilterOperator.BiggerEqual,
                Value = "1",
                IsNeedCast = false
            });

            using (Fixture.CreateScope(_adminUser))
            {
                var allWithFilter = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, QueryType.Scheduled, 100, 1, "InterviewID", "true", filterId);

                var combinedResult = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, QueryType.Scheduled, 100, 1, "InterviewID",
                    "priority eq 100", filterId);

                Assert.True(allWithFilter.TotalCount > combinedResult.TotalCount,
                    "Combining advanced filter with quick filter should narrow results");
                Assert.Equal(1, combinedResult.TotalCount);
                Assert.Equal(100, combinedResult.Items.First().Priority);
            }
        }

        [Fact]
        public async Task GetInterviews_AdvancedFilterWithSubfilter_AppliesBothConditions()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var surveyId = context.Surveys["S1"].SurveyId;
            var companyId = context.Company.Id;

            var subFilterId = await _filtersQueries.AddFilter(companyId,
                $"subPhoneFilter{projectId}", "subfilter by phone prefix", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = subFilterId,
                Table = (int)TableTypes.Interview,
                Column = "TelephoneNumber",
                Type = (int)VariableTypes.String,
                Sign = (int)FilterOperator.Like,
                Value = "%123",
                IsNeedCast = false
            });

            var parentFilterId = await _filtersQueries.AddFilter(companyId,
                $"parentFilter{projectId}", "parent with subfilter + ITS check", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = parentFilterId,
                Table = (int)TableTypes.Interview,
                Column = "TransientState",
                Type = (int)VariableTypes.Integer,
                Sign = (int)FilterOperator.Equal,
                Value = "13",
                IsNeedCast = false
            });
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = parentFilterId,
                Table = (int)TableTypes.Subfilter,
                Column = "",
                Type = (int)VariableTypes.Subfilter,
                Sign = (int)FilterOperator.Subfilter,
                Value = subFilterId.ToString(),
                IsNeedCast = false
            });

            using (Fixture.CreateScope(_adminUser))
            {
                var result = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, QueryType.All, 100, 1, "InterviewID", "true", parentFilterId);

                Assert.True(result.TotalCount > 0, "Parent filter with subfilter should return results");
                foreach (var item in result.Items)
                {
                    Assert.Equal(13, item.ExtendedStatusId);
                    Assert.EndsWith("123", item.TelephoneNumber);
                }
            }
        }

        [Fact]
        public async Task GetInterviews_NonExistentFilter_ReturnsError()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;

            using (Fixture.CreateScope(_adminUser))
            {
                await Assert.ThrowsAnyAsync<Exception>(async () =>
                    await Fixture.InterviewsService.GetInterviewsOld(
                        projectId, QueryType.All, 100, 1, "InterviewID", "true", 999999));
            }
        }

        [Fact]
        public async Task GetInterviews_FilterIdZero_ReturnsError()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;

            using (Fixture.CreateScope(_adminUser))
            {
                await Assert.ThrowsAnyAsync<Exception>(async () =>
                    await Fixture.InterviewsService.GetInterviewsOld(
                        projectId, QueryType.All, 100, 1, "InterviewID", "true", 0));
            }
        }

        [Theory]
        [InlineData(QueryType.All)]
        [InlineData(QueryType.Scheduled)]
        public async Task GetInterviews_AdvancedFilterOnCallField_WorksForAllAndScheduledViews(QueryType mode)
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;
            var surveyId = context.Surveys["S1"].SurveyId;
            var companyId = context.Company.Id;

            var filterId = await _filtersQueries.AddFilter(companyId,
                $"priorityFilterFor{mode}{projectId}", "priority filter", 1, surveyId, 0);
            await _filtersQueries.AddFilterField(companyId, new BvFilterFields
            {
                FilterSid = filterId,
                Table = (int)TableTypes.Call,
                Column = "Priority",
                Type = (int)VariableTypes.Integer,
                Sign = (int)FilterOperator.BiggerEqual,
                Value = "1",
                IsNeedCast = false
            });

            using (Fixture.CreateScope(_adminUser))
            {
                var result = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId, mode, 100, 1, "InterviewID", "true", filterId);

                Assert.True(result.TotalCount > 0,
                    $"Call field filter should return results for {mode} view");
                foreach (var item in result.Items)
                {
                    Assert.True(item.Priority >= 1, $"Priority should be >= 1 but was {item.Priority}");
                }
            }
        }

        private async Task CheckFilterOptions(
            string projectId,
            QueryType mode,
            List<CheckFilterValue> filterValues
        )
        {
            int top = 100;
            int skip = 1;
            string orderBy = "telephoneNumber";

            foreach (var checkValue in filterValues)
            {
                var filter = checkValue.GetFilter();

                var odataResult = await Fixture.InterviewsService.GetInterviewsOld(
                    projectId,
                    mode,
                    top,
                    skip,
                    orderBy,
                    filter
                );

                var expected = checkValue.GetExpected();

                if (checkValue.GetExpected() == odataResult.TotalCount)
                {
                    Assert.Equal(expected, odataResult.TotalCount);
                }
                else
                {
                    throw new Exception($"Filter: {filter} Expected: {expected} Actual: {odataResult.TotalCount}");
                }

            }
        }

        public class CheckFilterValue
        {
            FilterValue[] _filterVlues;
            int _expectedRowsNumber;

            public CheckFilterValue(
                int expectedRowsNumber,
                params FilterValue[] filterVlues
            )
            {
                _filterVlues = filterVlues;
                _expectedRowsNumber = expectedRowsNumber;
            }
            public int GetExpected() => _expectedRowsNumber;

            public string GetFilter()
            {
                var filtersList = new List<string>();
                foreach (var filter in _filterVlues)
                {
                    var filterValue = "";
                    switch (filter.FilterOperator)
                    {
                        case "contains":
                        case "startswith":
                        case "endsWith":
                            filterValue = $"{filter.FilterOperator}({filter.PropertyName}, '{filter.Value}')";
                            break;
                        case "in":
                            filterValue = $"{filter.PropertyName} {filter.FilterOperator} ({filter.Value})";
                            break;
                        case "not in":
                            filterValue = $"({filter.PropertyName} in ({filter.Value})) eq false";
                            break;
                        default:
                            object typedValue;
                            if (filter.Value is int)
                            {
                                typedValue = filter.Value;
                            }
                            else if (filter.Value is DateTime)
                            {
                                typedValue = $"{filter.Value:O}";
                            }
                            else
                            {
                                typedValue = $"'{filter.Value}'";
                            }
                            filterValue = $"{filter.PropertyName} {filter.FilterOperator} {typedValue}";
                            break;
                    }
                    filtersList.Add($"({filterValue})");
                }
                return string.Join(" AND ", filtersList);
            }
        }

        public class FilterValue
        {
            public string PropertyName;
            public string FilterOperator;
            public object Value;
            public FilterValue(string name, string filterOperator, object value)
            {
                PropertyName = name;
                FilterOperator = filterOperator;
                Value = value;
            }
        }
    }
}
