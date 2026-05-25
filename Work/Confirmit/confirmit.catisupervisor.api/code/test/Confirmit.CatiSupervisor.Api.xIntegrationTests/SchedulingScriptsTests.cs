using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class SchedulingScriptsTests : IntegrationTestBase<SchedulingScriptsFixture>, IClassFixture<SchedulingScriptsFixture>
    {
        private readonly SchedulingQueries _schedulingQueries = new();
        
        public SchedulingScriptsTests(ITestOutputHelper outputHelper, SchedulingScriptsFixture fixture) : base(outputHelper, fixture)
        {

        }

        [Fact]
        public async Task GetSchedulingScriptErrors_CorrectErrorData()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(){
                        Tag = "S1"
                    }
                ]

            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithCatiSchedulingPermission(context);
            using (Fixture.CreateScope(user))
            {
                var surveyName = context.Surveys["S1"].ProjectId;
                var surveyDescription = context.Surveys["S1"].Data.Name;
                var surveySid = context.Surveys["S1"].SurveyId;
                var scheduleId = await _schedulingQueries.GetScheduleId(context.Company.Id);

                BvScheduleError error = new BvScheduleError()
                {
                    Action = "2",
                    ExtendedStatus = "Some Status",
                    InterviewId = 123,
                    RuleNumber = "3",
                    ScheduleId = scheduleId,
                    SurveySid = surveySid,
                    Timestamp = DateTime.Now,
                    TriggeredBy = "Trigger",
                    Message = "Error message",
                };

                await _schedulingQueries.CreateScheduleError(context.Company.Id, error);

                var schedulingErrors = await Fixture.SchedulingScriptService.GetScheduleErrors(scheduleId);

                Assert.NotNull(schedulingErrors);
                Assert.NotEmpty(schedulingErrors);

                var errorInfo = schedulingErrors.FirstOrDefault();

                Assert.Equal(error.Action, errorInfo.Action);
                Assert.Equal(error.ExtendedStatus, errorInfo.ExtendedStatus);
                Assert.Equal(error.InterviewId, errorInfo.RespondentId);
                Assert.Equal(error.RuleNumber, errorInfo.Rule);
                Assert.Equal(error.ScheduleId, errorInfo.ScheduleId);
                Assert.Equal(surveyName, errorInfo.ProjectId);
                Assert.Equal(surveyDescription, errorInfo.SurveyName);
                Assert.Equal(error.Timestamp.ToString(), errorInfo.Timestamp.ToString());
                Assert.Equal(error.TriggeredBy, errorInfo.TriggeredBy);
                Assert.Equal(error.Message, errorInfo.Message);
            }
        }

        [Fact]
        public async Task GetSchedulingInfo_CorrectData()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var scheduleId = await _schedulingQueries.GetScheduleId(Fixture.TestCompanyId);

                var schedule = await Fixture.SchedulingScriptService.GetSchedule(scheduleId);
                var scheduleName = await Fixture.GetScheduleName(Fixture.TestCompanyId, scheduleId);

                Assert.NotNull(schedule);
                Assert.Equal(scheduleName, schedule.Name);
                Assert.Equal(scheduleId, schedule.ScheduleId);
            }
        }

        [Fact]
        public async Task GetAllSchedulingInfo_CorrectData()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var schedules = (await Fixture.SchedulingScriptService.GetAll()).OrderBy(x => x.ScheduleId).ToList();
                var testSchedules = (await Fixture.GetAll(Fixture.TestCompanyId)).OrderBy(x => x.ScheduleId).ToList();

                foreach (var testSchedule in testSchedules)
                {
                    var schedule = schedules.Single(x => x.ScheduleId == testSchedule.ScheduleId);
                    Assert.Equal(testSchedule.Name, schedule.Name);
                }
            }
        }
    }
}
