using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class InterviewsTests : IntegrationTestBase<InterviewsFixture>, IClassFixture<InterviewsFixture>
    {
        private readonly InterviewerQueries _interviewerQueries;

        public InterviewsTests(ITestOutputHelper outputHelper, InterviewsFixture fixture) : base(outputHelper, fixture)
        {
            _interviewerQueries = new InterviewerQueries();
        }

        private static SharedSurvey Survey1 = new SharedSurvey();

        [Fact]
        public async Task CreatingSurvey_GettingInterviewsWithOData_CorrectDataExpected()
        {
            var time = DateTime.Now;
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview(){ Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call() { State = CallState.DisabledByUser } },
                            new Interview(){ Tag = "S1.I2", RespondentName="testName2", TelephoneNumber="2123", Call = new Call() { State = CallState.Scheduled, Priority = 100, TimeInShift = time } },
                            new Interview(){ Tag = "S1.I3", RespondentName="testName3", TelephoneNumber="3123", Call = new Call() { State = CallState.Scheduled, Priority = 10 } }
                        ]
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, context.Persons["P1"].Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);

            int callId1 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            int callId2 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);
            int callId3 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);

            var apptTime = time.AddDays(1);
            var apptExp = time.AddDays(2);
            await Fixture.CreateAppointment(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id, apptTime, apptExp);

            var lastCallTime = time.AddDays(-1);
            await Fixture.SetLastCall(context.Company.Id, context.Persons["P1"].Id, lastCallTime, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);

            using (var scope = Fixture.CreateScope(user))
            {
                int top = 10;
                int skip = 1;
                string orderBy = "telephoneNumber";
                string filter = null;

                var odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(3, odataResult.TotalCount);

                var interview2 = odataResult.Items.ToArray()[0];
                var interview3 = odataResult.Items.ToArray()[1];

                Assert.Equal(context.Surveys["S1"].ProjectId, interview2.SurveyId);
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);
                Assert.Equal((int)context.Interviews["S1.I2"].Data.Call.State, interview2.CallState);
                Assert.Equal(callId2, interview2.CallId);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.Priority, interview2.Priority);
                Assert.Equal(context.Interviews["S1.I2"].Data.RespondentName, interview2.RespondentName);
                Assert.Equal(context.Interviews["S1.I2"].Data.TelephoneNumber, interview2.TelephoneNumber);
                Assert.Equal(context.Persons["P1"].Data.Name, interview2.AssignedResourceName);
                Assert.Equal(context.Persons["P1"].Id, interview2.AssignedResourceId);
                Assert.Null(interview2.AppointmentTime);
                Assert.Null(interview2.AppointmentExpiration);
                Assert.Equal("", interview2.LastInterviewerName);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.TimeInShift, interview2.TimeToCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Fresh sample", interview2.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview2.ExtendedStatusId);
                Assert.Equal((int)Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview2.ReviewStatus);
                Assert.Equal("Any Valid", interview2.ShiftType);
                Assert.Equal("", interview2.TimezoneName);

                Assert.Equal(context.Surveys["S1"].ProjectId, interview3.SurveyId);
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);
                Assert.Equal((int)context.Interviews["S1.I3"].Data.Call.State, interview3.CallState);
                Assert.Equal(callId3, interview3.CallId);
                Assert.Equal(context.Interviews["S1.I3"].Data.Call.Priority, interview3.Priority);
                Assert.Equal(context.Interviews["S1.I3"].Data.RespondentName, interview3.RespondentName);
                Assert.Equal(context.Interviews["S1.I3"].Data.TelephoneNumber, interview3.TelephoneNumber);
                Assert.Equal("", interview3.AssignedResourceName);
                Assert.Equal(lastCallTime, interview3.TimeOfLastCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(context.Persons["P1"].Data.Name, interview3.LastInterviewerName);
                Assert.Equal(apptTime, interview3.AppointmentTime.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(apptExp, interview3.AppointmentExpiration.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Fresh sample", interview3.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview3.ExtendedStatusId);
                Assert.Equal((int)Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview3.ReviewStatus);
                Assert.Equal("Any Valid", interview3.ShiftType);
                Assert.Equal("", interview3.TimezoneName);

                top = 10;
                skip = 0;
                orderBy = "interviewId";
                filter = "extendedStatusName eq 'Completed'";

                odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);

                var interview1 = odataResult.Items.ToArray()[0];

                Assert.Equal(context.Surveys["S1"].ProjectId, interview1.SurveyId);
                Assert.Equal(context.Interviews["S1.I1"].Id, interview1.InterviewId);
                Assert.Equal((int)context.Interviews["S1.I1"].Data.Call.State, interview1.CallState);
                Assert.Equal(callId1, interview1.CallId);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.Priority, interview1.Priority);
                Assert.Equal(context.Interviews["S1.I1"].Data.RespondentName, interview1.RespondentName);
                Assert.Equal(context.Interviews["S1.I1"].Data.TelephoneNumber, interview1.TelephoneNumber);
                Assert.Equal("", interview1.AssignedResourceName);
                Assert.Null(interview1.AppointmentTime);
                Assert.Null(interview1.AppointmentExpiration);
                Assert.Equal("", interview1.LastInterviewerName);
                Assert.Equal("Completed", interview1.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.Completed, interview1.ExtendedStatusId);
                Assert.Equal((int)Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview1.ReviewStatus);
                Assert.Equal("Any Valid", interview1.ShiftType);
                Assert.Equal("", interview1.TimezoneName);

                top = 10;
                skip = 0;
                orderBy = "assignedResourceName";
                filter = "assignedResourceName ne ''";

                odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);
                Assert.Equal(context.Interviews["S1.I2"].Id, odataResult.Items.ToArray()[0].InterviewId);

                top = 10;
                skip = 0;
                orderBy = "priority";
                filter = "priority ge 5";

                odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(2, odataResult.TotalCount);
                Assert.Equal(context.Interviews["S1.I3"].Id, odataResult.Items.ToArray()[0].InterviewId);
                Assert.Equal(context.Interviews["S1.I2"].Id, odataResult.Items.ToArray()[1].InterviewId);

                top = 10;
                skip = 0;
                orderBy = "lastInterviewerName";
                filter = "lastInterviewerName ne ''";

                odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);
                Assert.Equal(context.Interviews["S1.I3"].Id, odataResult.Items.ToArray()[0].InterviewId);

                top = 10;
                skip = 0;
                orderBy = "timeOfLastCall";
                filter = $"timeOfLastCall ge {DateTime.Now.AddDays(-5).ToString("yyyy-MM-ddTHH:mm:ss.fffffffK")}";

                odataResult = await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);
                Assert.Equal(context.Interviews["S1.I3"].Id, odataResult.Items.ToArray()[0].InterviewId);
            }
        }

        [Fact]
        public async Task CreatingSurvey_GettingInterviewsWithPaging_CorrectDataExpected()
        {
            var time = DateTime.Now;
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", RespondentName = "testName1", TelephoneNumber = "1123", Call = new Call() { State = CallState.Scheduled, Priority = 10 } },
                            new Interview() { Tag = "S1.I2", RespondentName = "testName2", TelephoneNumber = "2123", Call = new Call() { State = CallState.Scheduled, Priority = 100, TimeInShift = time } },
                            new Interview() { Tag = "S1.I3", RespondentName = "testName3", TelephoneNumber = "3123", ITS = 13, Call = new Call() { State = CallState.DisabledByUser }, },
                            new Interview() { Tag = "S1.I4", RespondentName = "testName4", TelephoneNumber = "4123", ITS = 13 }
                        ]
                    }
                ],
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, context.Persons["P1"].Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);

            int callId1 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            int callId2 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);
            int callId3 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);
            await Fixture.DeleteCall(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I4"].Id);

            var apptTime = time.AddDays(1);
            var apptExp = time.AddDays(2);
            await Fixture.CreateAppointment(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id, apptTime, apptExp);

            var lastCallTime = time.AddDays(-1);
            await Fixture.SetLastCall(context.Company.Id, context.Persons["P1"].Id, lastCallTime, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);

            using (var scope = Fixture.CreateScope(user))
            {
                var interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 2, 1, null, null, null, null, null);
                Assert.Equal(4, interviews.TotalCount);
                Assert.Equal(2, interviews.ItemCount);

                var interview1 = interviews.Items.ToArray()[0];
                var interview2 = interviews.Items.ToArray()[1];

                Assert.Equal(context.Surveys["S1"].ProjectId, interview1.SurveyId);
                Assert.Equal(context.Interviews["S1.I1"].Id, interview1.InterviewId);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.State, interview1.CallState);
                Assert.Equal(callId1, interview1.CallId);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.Priority, interview1.Priority);
                Assert.Equal(context.Interviews["S1.I1"].Data.RespondentName, interview1.RespondentName);
                Assert.Equal(context.Interviews["S1.I1"].Data.TelephoneNumber, interview1.TelephoneNumber);
                Assert.Equal("", interview1.AssignedResourceName);
                Assert.Null(interview1.AssignedResourceId);
                Assert.Null(interview1.AppointmentTime);
                Assert.Null(interview1.AppointmentExpiration);
                Assert.Equal("", interview1.LastInterviewerName);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.TimeInShift, interview1.TimeToCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Fresh sample", interview1.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview1.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview1.ReviewStatus);
                Assert.Equal("Any Valid", interview1.ShiftType);
                Assert.Equal("", interview1.TimezoneName);

                Assert.Equal(context.Surveys["S1"].ProjectId, interview2.SurveyId);
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.State, interview2.CallState);
                Assert.Equal(callId2, interview2.CallId);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.Priority, interview2.Priority);
                Assert.Equal(context.Interviews["S1.I2"].Data.RespondentName, interview2.RespondentName);
                Assert.Equal(context.Interviews["S1.I2"].Data.TelephoneNumber, interview2.TelephoneNumber);
                Assert.Equal(context.Persons["P1"].Data.Name, interview2.AssignedResourceName);
                Assert.Equal(context.Persons["P1"].Id, interview2.AssignedResourceId);
                Assert.Null(interview2.AppointmentTime);
                Assert.Null(interview2.AppointmentExpiration);
                Assert.Equal("Fresh sample", interview2.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview2.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview2.ReviewStatus);
                Assert.Equal("Any Valid", interview2.ShiftType);
                Assert.Equal("", interview2.TimezoneName);

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 2, 2, null, null, null, null, null);
                Assert.Equal(4, interviews.TotalCount);
                Assert.Equal(2, interviews.ItemCount);

                var interview3 = interviews.Items.ToArray()[0];

                Assert.Equal(context.Surveys["S1"].ProjectId, interview3.SurveyId);
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);
                Assert.Equal(context.Interviews["S1.I3"].Data.Call.State, interview3.CallState);
                Assert.Equal(callId3, interview3.CallId);
                Assert.Equal(context.Interviews["S1.I3"].Data.Call.Priority, interview3.Priority);
                Assert.Equal(context.Interviews["S1.I3"].Data.RespondentName, interview3.RespondentName);
                Assert.Equal(context.Interviews["S1.I3"].Data.TelephoneNumber, interview3.TelephoneNumber);
                Assert.Equal("", interview3.AssignedResourceName);
                Assert.Null(interview3.AssignedResourceId);
                Assert.Equal(context.Persons["P1"].Data.Name, interview3.LastInterviewerName);
                Assert.Equal(lastCallTime, interview3.TimeOfLastCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(context.Persons["P1"].Data.Name, interview3.LastInterviewerName);
                Assert.Equal(apptTime, interview3.AppointmentTime.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(apptExp, interview3.AppointmentExpiration.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Completed", interview3.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.Completed, interview3.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview3.ReviewStatus);
                Assert.Equal("Any Valid", interview3.ShiftType);
                Assert.Equal("", interview3.TimezoneName);

                int[] extendedStatus = [(int)CallOutcome.Completed];
                CallState[] callState = null;
                string assignedTo = null;
                string lastInterviewerId = null;
                bool? scheduled = true;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(1, interviews.TotalCount);
                Assert.Equal(1, interviews.ItemCount);

                interview3 = interviews.Items.ToArray()[0];
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);

                extendedStatus = [(int)CallOutcome.Completed];
                callState = null;
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = false;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(1, interviews.TotalCount);
                Assert.Equal(1, interviews.ItemCount);

                var interview4 = interviews.Items.ToArray()[0];
                Assert.Equal(context.Interviews["S1.I4"].Id, interview4.InterviewId);

                extendedStatus = null;
                callState = [CallState.Scheduled];
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = null;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(2, interviews.TotalCount);
                Assert.Equal(2, interviews.ItemCount);

                interview1 = interviews.Items.ToArray()[0];
                interview2 = interviews.Items.ToArray()[1];
                Assert.Equal(context.Interviews["S1.I1"].Id, interview1.InterviewId);
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);

                extendedStatus = null;
                callState = null;
                assignedTo = context.Persons["P1"].Data.Name;
                lastInterviewerId = null;
                scheduled = null;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(1, interviews.TotalCount);
                Assert.Equal(1, interviews.ItemCount);

                interview2 = interviews.Items.ToArray()[0];
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);


                extendedStatus = null;
                callState = null;
                assignedTo = null;
                lastInterviewerId = context.Persons["P1"].Data.Name;
                scheduled = null;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(1, interviews.TotalCount);
                Assert.Equal(1, interviews.ItemCount);

                interview3 = interviews.Items.ToArray()[0];
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);

                extendedStatus = null;
                callState = [CallState.Scheduled, CallState.DisabledByUser];
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = null;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(3, interviews.TotalCount);
                Assert.Equal(3, interviews.ItemCount);

                extendedStatus = [(int)CallOutcome.Completed, (int)CallOutcome.FreshSample];
                callState = null;
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = null;

                interviews = await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                Assert.Equal(4, interviews.TotalCount);
                Assert.Equal(4, interviews.ItemCount);
            }
        }

        [Fact]
        public async Task CreatingSurvey_GettingInterviewsWithStreaming_CorrectDataExpected()
        {
            var time = DateTime.Now;
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", RespondentName = "testName1", TelephoneNumber = "1123", Call = new Call() { State = CallState.Scheduled, Priority = 10 } },
                            new Interview() { Tag = "S1.I2", RespondentName = "testName2", TelephoneNumber = "2123", Call = new Call() { State = CallState.Scheduled, Priority = 100, TimeInShift = time } },
                            new Interview() { Tag = "S1.I3", RespondentName = "testName3", TelephoneNumber = "3123", ITS = 13, Call = new Call() { State = CallState.DisabledByUser } },
                            new Interview() { Tag = "S1.I4", RespondentName = "testName4", TelephoneNumber = "4567", ITS = 13 }
                        ]
                    }
                ],
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await _interviewerQueries.AssignCallToInterviewer(context.Company.Id, context.Persons["P1"].Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);

            int callId1 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            int callId2 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id);
            int callId3 = await Fixture.GetCallId(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);
            await Fixture.DeleteCall(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I4"].Id);

            var apptTime = time.AddDays(1);
            var apptExp = time.AddDays(2);
            await Fixture.CreateAppointment(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id, apptTime, apptExp);

            var lastCallTime = time.AddDays(-1);
            await Fixture.SetLastCall(context.Company.Id, context.Persons["P1"].Id, lastCallTime, context.Surveys["S1"].SurveyId, context.Interviews["S1.I3"].Id);

            using (var scope = Fixture.CreateScope(user))
            {
                var resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, null, null, null, null, null);
                var content = await resp.Content.ReadAsStringAsync();
                var interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Equal(4, interviews.Count);

                var interview1 = interviews[0];
                var interview2 = interviews[1];
                var interview3 = interviews[2];
                var interview4 = interviews[3];

                var interviewDictionary = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<Dictionary<string, string>>(x)).ToList()[0];

                var properties = interviewDictionary.Keys.ToList();
                var values = interviewDictionary.Values.ToList();
                Assert.True(properties.All(x => Char.IsLower(x[0]))); //check all properties starts with lowercase letters

                Assert.True(values.All(x => x != null)); //check null values are not included
                Assert.DoesNotContain("assignedResourceId", properties);
                Assert.DoesNotContain("appointmentTime", properties);
                Assert.DoesNotContain("appointmentExpiration", properties);

                Assert.Equal("notSentToReview", interviewDictionary["reviewStatus"]); //check enums are serialized as strings

                Assert.EndsWith("+00:00", interviewDictionary["timeOfLastCall"]); //check date is in utc

                Assert.Equal(context.Surveys["S1"].ProjectId, interview1.SurveyId);
                Assert.Equal(context.Interviews["S1.I1"].Id, interview1.InterviewId);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.State, interview1.CallState);
                Assert.Equal(callId1, interview1.CallId);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.Priority, interview1.Priority);
                Assert.Equal(context.Interviews["S1.I1"].Data.RespondentName, interview1.RespondentName);
                Assert.Equal(context.Interviews["S1.I1"].Data.TelephoneNumber, interview1.TelephoneNumber);
                Assert.Equal("", interview1.AssignedResourceName);
                Assert.Null(interview1.AssignedResourceId);
                Assert.Null(interview1.AppointmentTime);
                Assert.Null(interview1.AppointmentExpiration);
                Assert.Equal("", interview1.LastInterviewerName);
                Assert.Equal(context.Interviews["S1.I1"].Data.Call.TimeInShift, interview1.TimeToCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Fresh sample", interview1.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview1.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview1.ReviewStatus);
                Assert.Equal("Any Valid", interview1.ShiftType);
                Assert.Equal("", interview1.TimezoneName);

                Assert.Equal(context.Surveys["S1"].ProjectId, interview2.SurveyId);
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.State, interview2.CallState);
                Assert.Equal(callId2, interview2.CallId);
                Assert.Equal(context.Interviews["S1.I2"].Data.Call.Priority, interview2.Priority);
                Assert.Equal(context.Interviews["S1.I2"].Data.RespondentName, interview2.RespondentName);
                Assert.Equal(context.Interviews["S1.I2"].Data.TelephoneNumber, interview2.TelephoneNumber);
                Assert.Equal(context.Persons["P1"].Data.Name, interview2.AssignedResourceName);
                Assert.Equal(context.Persons["P1"].Id, interview2.AssignedResourceId);
                Assert.Null(interview2.AppointmentTime);
                Assert.Null(interview2.AppointmentExpiration);
                Assert.Equal("Fresh sample", interview2.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.FreshSample, interview2.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview2.ReviewStatus);
                Assert.Equal("Any Valid", interview2.ShiftType);
                Assert.Equal("", interview2.TimezoneName);

                Assert.Equal(context.Surveys["S1"].ProjectId, interview3.SurveyId);
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);
                Assert.Equal(context.Interviews["S1.I3"].Data.Call.State, interview3.CallState);
                Assert.Equal(callId3, interview3.CallId);
                Assert.Equal(context.Interviews["S1.I3"].Data.Call.Priority, interview3.Priority);
                Assert.Equal(context.Interviews["S1.I3"].Data.RespondentName, interview3.RespondentName);
                Assert.Equal(context.Interviews["S1.I3"].Data.TelephoneNumber, interview3.TelephoneNumber);
                Assert.Equal("", interview3.AssignedResourceName);
                Assert.Null(interview3.AssignedResourceId);
                Assert.Equal(context.Persons["P1"].Data.Name, interview3.LastInterviewerName);
                Assert.Equal(lastCallTime, interview3.TimeOfLastCall.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(context.Persons["P1"].Data.Name, interview3.LastInterviewerName);
                Assert.Equal(apptTime, interview3.AppointmentTime.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal(apptExp, interview3.AppointmentExpiration.Value, new TimeSpan(0, 0, 0, 1));
                Assert.Equal("Completed", interview3.ExtendedStatusName);
                Assert.Equal((int)CallOutcome.Completed, interview3.ExtendedStatusId);
                Assert.Equal(Domain.Models.Api.Survey.ReviewStatus.NotSentToReview, interview3.ReviewStatus);
                Assert.Equal("Any Valid", interview3.ShiftType);
                Assert.Equal("", interview3.TimezoneName);

                int[] extendedStatus = [(int)CallOutcome.Completed];
                CallState[] callState = null;
                string assignedTo = null;
                string lastInterviewerId = null;
                bool scheduled = true;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Single(interviews);
                interview3 = interviews[0];
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);

                extendedStatus = null;
                callState = [CallState.Scheduled];
                assignedTo = null;
                lastInterviewerId = null;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Equal(2, interviews.Count());
                interview1 = interviews[0];
                interview2 = interviews[1];
                Assert.Equal(context.Interviews["S1.I1"].Id, interview1.InterviewId);
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);


                extendedStatus = null;
                callState = null;
                assignedTo = context.Persons["P1"].Data.Name;
                lastInterviewerId = null;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Single(interviews);
                interview2 = interviews[0];
                Assert.Equal(context.Interviews["S1.I2"].Id, interview2.InterviewId);


                extendedStatus = null;
                callState = null;
                assignedTo = null;
                lastInterviewerId = context.Persons["P1"].Data.Name;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Single(interviews);
                interview3 = interviews[0];
                Assert.Equal(context.Interviews["S1.I3"].Id, interview3.InterviewId);

                extendedStatus = null;
                callState = null;
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = true;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Equal(3, interviews.Count);
                Assert.DoesNotContain(interviews, x => x.InterviewId == context.Interviews["S1.I4"].Id);

                extendedStatus = null;
                callState = null;
                assignedTo = null;
                lastInterviewerId = null;
                scheduled = false;

                resp = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, extendedStatus, callState, scheduled, assignedTo, lastInterviewerId);
                content = await resp.Content.ReadAsStringAsync();
                interviews = content.Split(Environment.NewLine).Where(x => !String.IsNullOrEmpty(x)).Select(x => JsonConvert.DeserializeObject<InterviewsListItem>(x)).ToList();

                Assert.Single(interviews);
                interview4 = interviews[0];
                Assert.Equal(context.Interviews["S1.I4"].Id, interview4.InterviewId);
            }
        }

        [Fact]
        public async Task GettingInterviewsList_NoProjectPermission_ForbiddenExpected()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1"
                    }
                ]
            }.CreateAsync(Fixture);

            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, 10, 0, null, null);
                    });
                Assert.Equal(System.Net.HttpStatusCode.Forbidden, ex.StatusCode);

                ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10, 1, null, null, null, null, null);
                    });
                Assert.Equal(System.Net.HttpStatusCode.Forbidden, ex.StatusCode);

                var res = await Fixture.InterviewsService.GetInterviewsStream(context.Surveys["S1"].Data.ProjectId, null, null, null, null, null);

                Assert.Equal(System.Net.HttpStatusCode.Forbidden, res.StatusCode);
            }
        }

        [Fact]
        public async Task GettingInterviews_TooBigTopValue_BadRequestExpected()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            using (var scope = Fixture.CreateScope(user))
            {
                int top = 10001;
                int skip = 1;
                string orderBy = "TelephoneNumber";
                string filter = null;

                var ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderBy, filter);
                    });
                Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.StatusCode);
                Assert.Equal("\"$top parameter should not be greater than 10000\"", ex.Content);

                ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviews(context.Surveys["S1"].Data.ProjectId, 10001, 1, null, null, null, null, null);
                    });
                Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.StatusCode);
                Assert.Equal("\"The PageSize limit is 10000.\"", ex.Content);
            }
        }

        [Fact]
        public async Task GettingInterviews_IncorrectSurveyId_NotFoundExpected()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviewsWithOData("p123", 10, 0, null, null);
                    });
                Assert.Equal(System.Net.HttpStatusCode.NotFound, ex.StatusCode);
                Assert.Equal("\"Survey with Id p123 not found\"", ex.Content);

                ex = await Assert.ThrowsAsync<Refit.ApiException>(
                    async Task () =>
                    {
                        await Fixture.InterviewsService.GetInterviews("p123", 10, 0, null, null, null, null, null);
                    });
                Assert.Equal(System.Net.HttpStatusCode.NotFound, ex.StatusCode);
                Assert.Equal("\"Survey with Id p123 not found\"", ex.Content);
            }
        }

        [Fact]
        public async Task GettingInterviews_IncorrectSyntax_BadRequestExpected()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1){
                        Tag = "S1"
                    }
                ]

            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSupervisePermission(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            using (var scope = Fixture.CreateScope(user))
            {
                var survey = context.Surveys["S1"];

                int top = 10;
                int skip = 0;
                string orderby = "123=";
                string filter = null;

                var ex = await Assert.ThrowsAsync<Refit.ApiException>(async Task () => { await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderby, filter); });
                Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.StatusCode);

                top = 10;
                skip = 0;
                orderby = null;
                filter = "123=";

                ex = await Assert.ThrowsAsync<Refit.ApiException>(async Task () => { await Fixture.InterviewsService.GetInterviewsWithOData(context.Surveys["S1"].Data.ProjectId, top, skip, orderby, filter); });
                Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.StatusCode);
            }
        }
    }
}
