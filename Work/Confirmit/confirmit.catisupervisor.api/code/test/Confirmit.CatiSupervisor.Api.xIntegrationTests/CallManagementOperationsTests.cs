using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Refit;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class CallManagementOperationsTests : IntegrationTestBase<InterviewsFixture>, IClassFixture<InterviewsFixture>
    {
        private readonly InterviewerQueries _interviewerQueries;
        private readonly DateTime _referenceTime = new DateTime(2023, 1, 1, 12, 0, 0);

        public CallManagementOperationsTests(ITestOutputHelper outputHelper, InterviewsFixture fixture)
            : base(outputHelper, fixture)
        {
            _interviewerQueries = new InterviewerQueries();
        }

        private static SharedSurvey Survey1 = new SharedSurvey();
        private static SharedSurvey Survey2 = new SharedSurvey();
        private static TestContext _context = null;
        private static IUserContext _user;

        public async Task<TestContext> PrepareData(DateTime time)
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1)
                    {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview()
                            {
                                Tag = "S1.I1",
                                RespondentName = "testName1",
                                TelephoneNumber = "1123",
                                ITS = 16,
                                Call = new Call() { State = CallState.Scheduled, Priority = 10 },
                            },
                            new Interview()
                            {
                                Tag = "S1.I2",
                                RespondentName = "testName2",
                                TelephoneNumber = "2123",
                                ITS = 16,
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
                                ITS = 16,
                                Call = new Call() { State = CallState.Scheduled },
                            },
                            new Interview()
                            {
                                Tag = "S1.I4",
                                RespondentName = "testName4",
                                TelephoneNumber = "4123",
                                ITS = 16,
                                Call = new Call() { State = CallState.Scheduled },
                            },
                            new Interview()
                            {
                                Tag = "S1.I5",
                                RespondentName = "testName5",
                                TelephoneNumber = "5123",
                                ITS = 16,
                                Call = new Call() { State = CallState.Scheduled },
                            },
                        ],
                    }
                ],
                Persons = [new Person() { Tag = "P1" }],
            }.CreateAsync(Fixture);

            _user = _user ?? await Fixture.CreateUserAsync(null, context, true);
            await Fixture.AssignPermissions(
                context.Surveys["S1"].ProjectId,
                _user,
                AccessLevel.Read,
                context,
                SurveyObjectPermission.SuperviseCati
            );

            _context = context;
            return context;
        }

        [Fact]
        public async Task EditSelectedCalls_ValidParameters_CallsEdited()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;

            using (var scope = Fixture.CreateScope(_user))
            {
                var parameters = new EditSelectedCallsParameters
                {
                    Ids = new[] { context.Interviews["S1.I1"].Id, context.Interviews["S1.I2"].Id },
                    TimeToCall = _referenceTime.AddHours(1),
                    TimeToExpire = _referenceTime.AddDays(1),
                    CallState = (int)CallState.DisabledByUser,
                    CallPriority = 50,
                    ShiftType = 1,
                    ExtendedStatus = 13,
                    DialingMode = 1
                };

                var result = await Fixture.CallManagementOperationsClient.EditSelectedCalls(projectId, parameters);
                var operation = await Fixture.WaitOperationCompleted(result.Id);

                Assert.Equal(2, operation.ProcessedItemsCount);

                var resp = await Fixture.InterviewsService.GetInterviewsOld(projectId, QueryType.All, 10, 0);
                var call1 = resp.Items.Single(c => c.InterviewId == context.Interviews["S1.I1"].Id);
                var call2 = resp.Items.Single(c => c.InterviewId == context.Interviews["S1.I2"].Id);

                Assert.Equal(50, call1.Priority);
                Assert.Equal(50, call2.Priority);
                Assert.Equal(CallState.DisabledByUser, call1.CallState);
                Assert.Equal(CallState.DisabledByUser, call2.CallState);
                Assert.Equal(13, call1.ExtendedStatusId);
                Assert.Equal(13, call2.ExtendedStatusId);
                Assert.Equal(1, call1.ShiftTypeId);
                Assert.Equal(1, call2.ShiftTypeId);
                Assert.Equal(DialingMode.Manual, call1.DialingMode);
                Assert.Equal(DialingMode.Manual, call2.DialingMode);
                Assert.Equal(_referenceTime.AddHours(1), call1.TimeToCall);
                Assert.Equal(_referenceTime.AddHours(1), call2.TimeToCall);
                Assert.Equal(_referenceTime.AddDays(1), call1.ExpireTime);
                Assert.Equal(_referenceTime.AddDays(1), call2.ExpireTime);
            }
        }

        [Fact]
        public async Task EditFilteredCalls_ValidParameters_CallsEdited()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var projectId = context.Surveys["S1"].Data.ProjectId;

            using (var scope = Fixture.CreateScope(_user))
            {
                var callProperties = new CallProperties
                {
                    TimeToCall = _referenceTime.AddHours(2),
                    TimeToExpire = _referenceTime.AddDays(2),
                    CallState = (int)CallState.Scheduled,
                    CallPriority = 3,
                    ShiftType = 1,
                    ExtendedStatus = 16,
                    DialingMode = 2
                };

                var filter = "callState eq 2 and priority lt 10";

                var result = await Fixture.CallManagementOperationsClient.EditFilteredCalls(projectId, callProperties, filter);

                var operation = await Fixture.WaitOperationCompleted(result.Id);

                Assert.Equal(3, operation.ProcessedItemsCount);

                var resp = await Fixture.InterviewsService.GetInterviewsOld(projectId, QueryType.All, 10, 0);
                var call1 = resp.Items.Single(c => c.InterviewId == context.Interviews["S1.I3"].Id);
                var call2 = resp.Items.Single(c => c.InterviewId == context.Interviews["S1.I4"].Id);
                var call3 = resp.Items.Single(c => c.InterviewId == context.Interviews["S1.I5"].Id);

                Assert.Equal(3, call1.Priority);
                Assert.Equal(3, call2.Priority);
                Assert.Equal(3, call3.Priority);
                Assert.Equal(CallState.Scheduled, call1.CallState);
                Assert.Equal(CallState.Scheduled, call2.CallState);
                Assert.Equal(CallState.Scheduled, call3.CallState);
                Assert.Equal(16, call1.ExtendedStatusId);
                Assert.Equal(16, call2.ExtendedStatusId);
                Assert.Equal(16, call3.ExtendedStatusId);
                Assert.Equal(1, call1.ShiftTypeId);
                Assert.Equal(1, call2.ShiftTypeId);
                Assert.Equal(1, call3.ShiftTypeId);
                Assert.Equal(DialingMode.Preview, call1.DialingMode);
                Assert.Equal(DialingMode.Preview, call2.DialingMode);
                Assert.Equal(DialingMode.Preview, call3.DialingMode);
                Assert.Equal(_referenceTime.AddHours(2), call1.TimeToCall);
                Assert.Equal(_referenceTime.AddHours(2), call2.TimeToCall);
                Assert.Equal(_referenceTime.AddHours(2), call3.TimeToCall);
                Assert.Equal(_referenceTime.AddDays(2), call1.ExpireTime);
                Assert.Equal(_referenceTime.AddDays(2), call2.ExpireTime);
                Assert.Equal(_referenceTime.AddDays(2), call3.ExpireTime);
            }
        }

        [Fact]
        public async Task EditSelectedCalls_InvalidProjectId_ReturnsForbidden()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var invalidProjectId = "invalid-project-id";

            using (var scope = Fixture.CreateScope(_user))
            {
                var parameters = new EditSelectedCallsParameters
                {
                    Ids = new[] { context.Interviews["S1.I2"].Id },
                    CallState = 3
                };

                var exception = await Assert.ThrowsAsync<ApiException>(() =>
                    Fixture.CallManagementOperationsClient.EditSelectedCalls(invalidProjectId, parameters));
                Assert.Equal(HttpStatusCode.Forbidden, exception.StatusCode);
            }
        }

        [Fact]
        public async Task EditFilteredCalls_InvalidProjectId_ReturnsForbidden()
        {
            var context = _context ?? await PrepareData(_referenceTime);
            var invalidProjectId = "invalid-project-id";

            using (var scope = Fixture.CreateScope(_user))
            {
                var callProperties = new CallProperties
                {
                    CallState = 3
                };

                var exception = await Assert.ThrowsAsync<ApiException>(() =>
                    Fixture.CallManagementOperationsClient.EditFilteredCalls(invalidProjectId, callProperties));
                Assert.Equal(HttpStatusCode.Forbidden, exception.StatusCode);
            }
        }
    }
}