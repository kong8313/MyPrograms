using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using System;
using System.Threading.Tasks;
using Xunit;
using System.Net;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    [Collection(TestCollections.SystemSettingsSpecificTests)]
    public class SupervisorsTestsSsSpecific : IntegrationTestBase<SupervisorsFixtureSsSpecific>, IClassFixture<SupervisorsFixtureSsSpecific>
    {
        private readonly SchedulingQueries _schedulingQueries = new();
        public SupervisorsTestsSsSpecific(SupervisorsFixtureSsSpecific fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }
        
        [Fact]
        public async Task SchedulingErrorsOccur_AlertSendIfSettingsMet()
        {
            var surveyContext = await new TestData
            {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                    }
                ],
                SystemSettings = new Dictionary<string, object>() {
                    { "Toggle.EnableAlertsConfiguration", "True" }
                }
            }.CreateAsync(Fixture);
            var supervisorContext = await Fixture.CreateAdminUserAsync(surveyContext);

            var trustedSubsystemContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(trustedSubsystemContext))
            {
                var user = supervisorContext;

                var result = await Fixture.SupervisorsClient.AddActiveSupervisor(user.UserName, user.CompanyId);
                await Fixture.UpdateActiveSuperisorCallCenter(user.CompanyId, user.UserName, 1);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                await Fixture.CheckSupervisorStatus(user.CompanyId, user.UserName, 1, 1);

                var scheduleId = await _schedulingQueries.GetScheduleId(user.CompanyId);

                BvScheduleError error = new BvScheduleError()
                {
                    Action = "2",
                    ExtendedStatus = "Some Status",
                    InterviewId = 123,
                    RuleNumber = "3",
                    ScheduleId = scheduleId,
                    SurveySid = surveyContext.Surveys["S1"].SurveyId,
                    Timestamp = DateTime.UtcNow,
                    TriggeredBy = "Trigger",
                    Message = "Error message",
                };

                // Default number of errors is 5
                for (var i = 0; i < 5; i++)
                {
                    await _schedulingQueries.CreateScheduleError(user.CompanyId, error);
                }

                var alertResponse = await Fixture.SupervisorsClient.TriggerAlertForSupervisors(user.CompanyId);
                Assert.Equal(HttpStatusCode.OK, alertResponse.StatusCode);
                var alertTriggerTime = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.SchedulingError, true);

                for (var i = 0; i < 5; i++)
                {
                    await _schedulingQueries.CreateScheduleError(user.CompanyId, error);
                }
                // Check alert not triggered because of delay
                alertResponse = await Fixture.SupervisorsClient.TriggerAlertForSupervisors(user.CompanyId);
                Assert.Equal(HttpStatusCode.OK, alertResponse.StatusCode);
                var alertTriggerTimeNew = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.SchedulingError, true);

                Assert.Equal(alertTriggerTime, alertTriggerTimeNew);

                result = await Fixture.SupervisorsClient.RemoveActiveSupervisor(user.UserName, user.CompanyId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                await Fixture.CleanUpErrors(user.CompanyId, AlertType.SchedulingError);
            }
        }
    }
}
