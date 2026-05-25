using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class CallHistoryTests : IntegrationTestBase<CallHistoryFixture>, IClassFixture<CallHistoryFixture>
    {
        private readonly CallHistoryQueries _callHistoryQueries;

        public CallHistoryTests(ITestOutputHelper outputHelper,
            CallHistoryFixture fixture) : base(outputHelper, fixture)
        {
            _callHistoryQueries = new CallHistoryQueries();
        }

        [Fact]
        public async Task CreatingCalls_GettingCallHistoryWithFilters_CorrectData()
        {
            var context = await new TestData {
                Surveys = [
                    new Survey() {
                        Tag = "S1",
                        Interviews = [
                            new Interview() { Tag = "S1.I1" },
                            new Interview() { Tag = "S1.I2" },
                            new Interview() { Tag = "S1.I3" }
                        ]
                    },
                    new Survey() {
                        Tag = "S2",
                        Interviews = [
                            new Interview() { Tag = "S2.I1" },
                            new Interview() { Tag = "S2.I2" },
                            new Interview() { Tag = "S2.I3" }
                        ]
                    }
                ],
                Persons = [
                    new Person() {
                        Tag = "P1"
                    },
                    new Person() {
                        Tag = "P2"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);

            using (Fixture.CreateScope(user))
            {
                var surveyId = context.Surveys["S1"].SurveyId;
                var surveyId2 = context.Surveys["S2"].SurveyId;
                var surveyName = context.Surveys["S1"].ProjectId;
                var surveyName2 = context.Surveys["S2"].ProjectId;
                var interviewerId1 = context.Persons["P1"].Id;
                var interviewerName1 = context.Persons["P1"].Data.Name;
                var interviewerId2 = context.Persons["P2"].Id;
                var interviewerName2 = context.Persons["P2"].Data.Name;

                DateTime start1 = DateTime.Now;
                DateTime start2 = DateTime.Now.AddMinutes(20);
                DateTime start3 = DateTime.Now.AddMinutes(-20);
                int historyId1 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I1"].Id, interviewerId1, start1,
                    10, "1234567890", CallOutcome.Completed, 1, 1, 4, 5, 6, 1);
                int historyId2 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I2"].Id, interviewerId1, start2,
                    5, "12345678901", CallOutcome.Completed, 2, 2, 7, 8, 9, 2,
                    custom1: "abc1", custom2: "efg2", custom3: "abc3", custom4: "efg4", custom5: "xxx5");
                int historyId3 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I3"].Id, interviewerId2, start3,
                    20, "12345678901", CallOutcome.Completed, 3, 3, 10, 11, 12, 3);

                int historyId4 = await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewerId1, start1,
                    10, "1234567890", CallOutcome.Completed);
                int historyId5 = await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I2"].Id, interviewerId1, start2,
                    5, "12345678901", CallOutcome.Completed);
                int historyId6 = await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I3"].Id, interviewerId2, start3,
                    20, "12345678901", CallOutcome.Completed);

                string[] surveyIds = [surveyName];

                var items = await Fixture.CallHistoryService.GetCallHistory(10, 1, surveyIds, null, null);

                Assert.Equal(3, items.Content.TotalCount);
                Assert.Equal(3, items.Content.Items.Count());

                var h1 = items.Content.Items.ToArray()[0];
                var h2 = items.Content.Items.ToArray()[1];
                var h3 = items.Content.Items.ToArray()[2];

                Assert.Equal(historyId1, h1.Id);
                Assert.Equal(historyId2, h2.Id);
                Assert.Equal(historyId3, h3.Id);

                Assert.Equal(interviewerId1, h1.InterviewerId);
                Assert.Equal(surveyName, h1.SurveyId);
                Assert.Equal("1234567890", h1.TelephoneNumber);
                Assert.Equal(interviewerName1, h1.InterviewerName);
                Assert.Equal(13, (int)h1.ExtendedStatus);
                Assert.Equal("1.1", h1.AaporCode);
                Assert.Equal(1, h1.WaitingTime);
                Assert.Equal(1, h1.OpenEndReviewDuration);
                Assert.Equal(4, h1.PreviewTime);
                Assert.Equal(5, h1.ConnectedTime);
                Assert.Equal(6, h1.WrapTime);
                Assert.Equal(1, h1.CallAttemptNumber);
                Assert.Equal("custom1", h1.Custom1);
                Assert.Equal("custom2", h1.Custom2);
                Assert.Equal("custom3", h1.Custom3);
                Assert.Equal("custom4", h1.Custom4);
                Assert.Equal("custom5", h1.Custom5);

                Assert.Equal(interviewerId1, h2.InterviewerId);
                Assert.Equal(surveyName, h2.SurveyId);
                Assert.Equal("12345678901", h2.TelephoneNumber);
                Assert.Equal(interviewerName1, h2.InterviewerName);
                Assert.Equal(13, (int)h2.ExtendedStatus);
                Assert.Equal("1.1", h2.AaporCode);
                Assert.Equal(2, h2.WaitingTime);
                Assert.Equal(2, h2.OpenEndReviewDuration);
                Assert.Equal(7, h2.PreviewTime);
                Assert.Equal(8, h2.ConnectedTime);
                Assert.Equal(9, h2.WrapTime);
                Assert.Equal(2, h2.CallAttemptNumber);
                Assert.Equal("abc1", h2.Custom1);
                Assert.Equal("efg2", h2.Custom2);
                Assert.Equal("abc3", h2.Custom3);
                Assert.Equal("efg4", h2.Custom4);
                Assert.Equal("xxx5", h2.Custom5);

                Assert.Equal(interviewerId2, h3.InterviewerId);
                Assert.Equal(surveyName, h3.SurveyId);
                Assert.Equal("12345678901", h3.TelephoneNumber);
                Assert.Equal(interviewerName2, h3.InterviewerName);
                Assert.Equal(13, (int)h3.ExtendedStatus);
                Assert.Equal("1.1", h3.AaporCode);
                Assert.Equal(3, h3.OpenEndReviewDuration);
                Assert.Equal(3, h3.WaitingTime);
                Assert.Equal(10, h3.PreviewTime);
                Assert.Equal(11, h3.ConnectedTime);
                Assert.Equal(12, h3.WrapTime);
                Assert.Equal(3, h3.CallAttemptNumber);
                Assert.Equal("custom1", h3.Custom1);
                Assert.Equal("custom2", h3.Custom2);
                Assert.Equal("custom3", h3.Custom3);
                Assert.Equal("custom4", h3.Custom4);
                Assert.Equal("custom5", h3.Custom5);

                Assert.Equal(10, h1.Duration);
                Assert.Equal(5, h2.Duration);
                Assert.Equal(20, h3.Duration);

                Assert.Equal(start1, h1.Time, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2, h2.Time, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start3, h3.Time, new TimeSpan(0, 0, 0, 1));

                Assert.Equal(start1.AddSeconds(10), h1.EndTime, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2.AddSeconds(5), h2.EndTime, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start3.AddSeconds(20), h3.EndTime, new TimeSpan(0, 0, 0, 1));


                items = await Fixture.CallHistoryService.GetCallHistory(1, 1, surveyIds, start1.AddSeconds(10), start2.AddSeconds(5 + 1));

                Assert.Equal(2, items.Content.TotalCount);
                Assert.Equal(1, items.Content.ItemCount);
                Assert.Equal(historyId1, items.Content.Items.ToArray()[0].Id);

                surveyIds = [surveyName, surveyName2];
                items = await Fixture.CallHistoryService.GetCallHistory(10, 1, surveyIds, null, null);
                Assert.Equal(6, items.Content.TotalCount);
                Assert.Equal(6, items.Content.ItemCount);

                //testing stream response
                surveyIds = [surveyName];
                var resp = await Fixture.CallHistoryService.GetCallHistoryAsStream(surveyIds, start1.AddSeconds(10), start2.AddSeconds(5 + 1));

                var content = await resp.Content.ReadAsStringAsync();

                var callsArray = content.Split().Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<CallHistory>(x))
                    .ToList();
                Assert.Equal(2, callsArray.Count);

                h1 = callsArray[0];
                h2 = callsArray[1];

                Assert.Equal(historyId1, h1.Id);
                Assert.Equal(historyId2, h2.Id);
                Assert.Equal(historyId3, h3.Id);

                Assert.Equal(interviewerId1, h1.InterviewerId);
                Assert.Equal(surveyName, h1.SurveyId);
                Assert.Equal("1234567890", h1.TelephoneNumber);
                Assert.Equal(interviewerName1, h1.InterviewerName);
                Assert.Equal(13, (int)h1.ExtendedStatus);
                Assert.Equal("1.1", h1.AaporCode);

                Assert.Equal(interviewerId1, h2.InterviewerId);
                Assert.Equal(surveyName, h2.SurveyId);
                Assert.Equal("12345678901", h2.TelephoneNumber);
                Assert.Equal(interviewerName1, h2.InterviewerName);
                Assert.Equal(13, (int)h2.ExtendedStatus);
                Assert.Equal("1.1", h2.AaporCode);

                Assert.Equal(10, h1.Duration);
                Assert.Equal(5, h2.Duration);

                Assert.Equal(start1, h1.Time, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2, h2.Time, new TimeSpan(0, 0, 0, 1));

                Assert.Equal(start1.AddSeconds(10), h1.EndTime, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2.AddSeconds(5), h2.EndTime, new TimeSpan(0, 0, 0, 1));
            }
        }

        [Fact]
        public async Task UserWithoutPermissionCreated_GettingCallHistory_ExceptionExpected()
        {
            var context = await new TestData { }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserAsync([], context, false);
            using (Fixture.CreateScope(user))
            {
                var callHistoryResponse = await Fixture.CallHistoryService.GetCallHistory(10, 1, null, null, null);
                Assert.Equal(HttpStatusCode.Forbidden, callHistoryResponse.StatusCode);

                var callHistoryOData = await Fixture.CallHistoryService.GetCallHistory(10, 0, null, null);

                Assert.Equal(HttpStatusCode.Forbidden, callHistoryOData.StatusCode);
            }
        }

        [Fact]
        public async Task UserWithCapiAdministrate_GettingCallHistory_ExceptionExpected()
        {
            var context = await new TestData { }.CreateAsync(Fixture);
            var user = await Fixture.CreateUserAsync([
                SystemPermissions.SystemCatiSuperviseSurveys, SystemPermissions.SystemCapiAdministrate
            ], context, true);

            using (Fixture.CreateScope(user))
            {
                var callHistoryResponse = await Fixture.CallHistoryService.GetCallHistory(10, 1, null, null, null);
                Assert.Equal(HttpStatusCode.Forbidden, callHistoryResponse.StatusCode);

                var callHistoryResponseOData = await Fixture.CallHistoryService.GetCallHistory(10, 1, null, null, null);
                await Fixture.CallHistoryService.GetCallHistory(10, 0, null, null);
                Assert.Equal(HttpStatusCode.Forbidden, callHistoryResponseOData.StatusCode);
            }
        }

        [Fact]
        public async Task UserWithCatiAdministrate_GettingCallHistory_OK()
        {
            var context = await new TestData { }.CreateAsync(Fixture);
            var user = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiAdministrate], context, false);

            using (Fixture.CreateScope(user))
            {
                var callHistoryResponse = await Fixture.CallHistoryService.GetCallHistory(10, 1, null, null, null);
                Assert.Equal(HttpStatusCode.OK, callHistoryResponse.StatusCode);

                var callHistoryOData = await Fixture.CallHistoryService.GetCallHistory(10, 0, null, null);

                Assert.Equal(HttpStatusCode.OK, callHistoryOData.StatusCode);
            }
        }

        [Fact]
        public async Task CreatingCalls_GettingCallHistoryWithOdata_CorrectData()
        {
            var context = await new TestData {
                Surveys = [
                    new Survey() {
                        Tag = "S1",
                        Interviews = [
                            new Interview() { Tag = "S1.I1" },
                            new Interview() { Tag = "S1.I2" },
                            new Interview() { Tag = "S1.I3" }
                        ]
                    }
                ],
                Persons = [
                    new Person() {
                        Tag = "P1"
                    },
                    new Person() {
                        Tag = "P2"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);

            using (Fixture.CreateScope(user))
            {
                var surveyId = context.Surveys["S1"].SurveyId;
                var surveyName = context.Surveys["S1"].ProjectId;
                var interviewerId1 = context.Persons["P1"].Id;
                var interviewerName1 = context.Persons["P1"].Data.Name;
                var interviewerId2 = context.Persons["P2"].Id;
                var interviewerName2 = context.Persons["P2"].Data.Name;

                DateTime start1 = DateTime.Now;
                DateTime start2 = DateTime.Now.AddMinutes(20);
                DateTime start3 = DateTime.Now.AddMinutes(-20);
                int historyId1 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I1"].Id, interviewerId1, start1,
                    10, "1234567890", CallOutcome.Completed);
                int historyId2 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I2"].Id, interviewerId1, start2,
                    5, "12345678901", CallOutcome.Completed,
                    1, 10, 1, 2, 3,
                    custom1: "abc1", custom2: "efg2", custom3: "abc3", custom4: "efg4", custom5: "xxx5");
                int historyId3 = await _callHistoryQueries.Add(context.Company.Id, surveyId, context.Interviews["S1.I3"].Id, interviewerId2, start3,
                    20, "12345678901", CallOutcome.Completed, 2, 7, 4, 5, 6);


                int top = 100;
                int skip = 0;
                string orderBy = "time";
                string filter = $"SurveyId eq '{surveyName}'";

                var items = await Fixture.CallHistoryService.GetCallHistory(top, skip, orderBy, filter);

                Assert.NotNull(items.Content);
                Assert.Equal(3, items.Content.TotalCount);
                Assert.Equal(3, items.Content.Items.Count());

                var h1 = items.Content.Items.ToArray()[1];
                var h2 = items.Content.Items.ToArray()[2];
                var h3 = items.Content.Items.ToArray()[0];

                Assert.Equal(historyId1, h1.Id);
                Assert.Equal(historyId2, h2.Id);
                Assert.Equal(historyId3, h3.Id);

                Assert.Equal(interviewerId1, h1.InterviewerId);
                Assert.Equal(surveyName, h1.SurveyId);
                Assert.Equal("1234567890", h1.TelephoneNumber);
                Assert.Equal(interviewerName1, h1.InterviewerName);
                Assert.Equal(13, (int)h1.ExtendedStatus);
                Assert.Equal("1.1", h1.AaporCode);
                Assert.Equal(0, h1.OpenEndReviewDuration);
                Assert.Equal(0, h1.PreviewTime);
                Assert.Equal(0, h1.ConnectedTime);
                Assert.Equal(0, h1.WrapTime);
                Assert.Equal("custom1", h1.Custom1);
                Assert.Equal("custom2", h1.Custom2);
                Assert.Equal("custom3", h1.Custom3);
                Assert.Equal("custom4", h1.Custom4);
                Assert.Equal("custom5", h1.Custom5);

                Assert.Equal(interviewerId1, h2.InterviewerId);
                Assert.Equal(surveyName, h2.SurveyId);
                Assert.Equal("12345678901", h2.TelephoneNumber);
                Assert.Equal(interviewerName1, h2.InterviewerName);
                Assert.Equal(13, (int)h2.ExtendedStatus);
                Assert.Equal("1.1", h2.AaporCode);
                Assert.Equal(1, h2.WaitingTime);
                Assert.Equal(10, h2.OpenEndReviewDuration);
                Assert.Equal(1, h2.PreviewTime);
                Assert.Equal(2, h2.ConnectedTime);
                Assert.Equal(3, h2.WrapTime);
                Assert.Equal("abc1", h2.Custom1);
                Assert.Equal("efg2", h2.Custom2);
                Assert.Equal("abc3", h2.Custom3);
                Assert.Equal("efg4", h2.Custom4);
                Assert.Equal("xxx5", h2.Custom5);

                Assert.Equal(interviewerId2, h3.InterviewerId);
                Assert.Equal(surveyName, h3.SurveyId);
                Assert.Equal("12345678901", h3.TelephoneNumber);
                Assert.Equal(interviewerName2, h3.InterviewerName);
                Assert.Equal(13, (int)h3.ExtendedStatus);
                Assert.Equal("1.1", h3.AaporCode);
                Assert.Equal(2, h3.WaitingTime);
                Assert.Equal(7, h3.OpenEndReviewDuration);
                Assert.Equal(4, h3.PreviewTime);
                Assert.Equal(5, h3.ConnectedTime);
                Assert.Equal(6, h3.WrapTime);
                Assert.Equal("custom1", h3.Custom1);
                Assert.Equal("custom2", h3.Custom2);
                Assert.Equal("custom3", h3.Custom3);
                Assert.Equal("custom4", h3.Custom4);
                Assert.Equal("custom5", h3.Custom5);

                Assert.Equal(10, h1.Duration);
                Assert.Equal(5, h2.Duration);
                Assert.Equal(20, h3.Duration);

                Assert.Equal(start1, h1.Time, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2, h2.Time, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start3, h3.Time, new TimeSpan(0, 0, 0, 1));

                Assert.Equal(start1.AddSeconds(10), h1.EndTime, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start2.AddSeconds(5), h2.EndTime, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(start3.AddSeconds(20), h3.EndTime, new TimeSpan(0, 0, 0, 1));

                orderBy = "duration";
                filter = $"interviewerId eq {interviewerId1} and interviewerName eq '{interviewerName1}'";

                items = await Fixture.CallHistoryService.GetCallHistory(top, skip, orderBy, filter);

                Assert.Equal(2, items.Content.TotalCount);
                Assert.Equal(historyId2, items.Content.Items.ToArray()[0].Id);
                Assert.Equal(historyId1, items.Content.Items.ToArray()[1].Id);

                orderBy = "endTime";
                filter = $"telephoneNumber eq '12345678901' and SurveyId eq '{surveyName}'";

                items = await Fixture.CallHistoryService.GetCallHistory(top, skip, orderBy, filter);

                Assert.Equal(2, items.Content.TotalCount);
                Assert.Equal(historyId3, items.Content.Items.ToArray()[0].Id);
                Assert.Equal(historyId2, items.Content.Items.ToArray()[1].Id);
            }
        }
    }
}