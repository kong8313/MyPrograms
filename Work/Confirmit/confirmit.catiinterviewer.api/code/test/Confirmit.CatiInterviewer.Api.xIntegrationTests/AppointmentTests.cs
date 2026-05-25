using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using xRetry;
using Xunit;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using Confirmit.CatiInterviewer.Api.Services;
using System.Linq;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class AppointmentTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public AppointmentTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
        }

        private static SharedSurvey Survey1 = new SharedSurvey();

        [Fact]
        public async Task StartInterview_InsertOrUpdateAppointment_CompleteInterview_Ok()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", TimeZoneId = "1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } },
            }.CreateAsync(Fixture);
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            //login
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                //start interview
                var api = scope.GetService<IInterviewerApi>();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                //check there are no appointments
                var appointment = await GetInterviewAppointmentAsync(scope);
                Assert.Null(appointment);

                var aData = new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = null,
                };

                //add appointment
                var response = await api.PutAppointmentAsync(aData, false);
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

                //check appointment exist
                appointment = await GetInterviewAppointmentAsync(scope);
                Assert.NotNull(appointment);

                CompareDates(appointmentDateTime, appointment.AppointmentDateTime);

                //insert invalid appointment
                response = await api.PutAppointmentAsync(new NewAppointmentData
                {
                    ExpirationDateTime = null,
                }, false);
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                Assert.Contains(MessageCode.InvalidAppointmentDateTime, await response.Content.ReadAsStringAsync());

                //insert invalid appointment
                appointmentDateTime = DateTime.UtcNow.AddDays(-1);
                response = await api.PutAppointmentAsync(new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = null,
                }, false);
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                Assert.Contains(MessageCode.InvalidAppointmentDateTime, await response.Content.ReadAsStringAsync());

                //insert invalid appointment
                appointmentDateTime = DateTime.UtcNow.AddDays(2);
                response = (await api.PutAppointmentAsync(new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = DateTime.MinValue,
                }, false));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                Assert.Contains(MessageCode.InvalidExpirationDateTime, await response.Content.ReadAsStringAsync());

                //insert invalid appointment
                var expirationDateTime = appointmentDateTime.AddDays(-1);
                response = (await api.PutAppointmentAsync(new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = expirationDateTime,
                }, false));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                Assert.Contains(MessageCode.InvalidExpirationDateTime, await response.Content.ReadAsStringAsync());

                //insert invalid appointment
                response = (await api.PutAppointmentAsync(new NewAppointmentData
                {
                    AppointmentDateTime = DateTime.UtcNow.AddDays(1),
                    TimeZoneId = -1
                }, false));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                Assert.Contains("Invalid TimezoneId", await response.Content.ReadAsStringAsync());
            }
        }

        [Fact]
        public async Task StartInterview_InsertAppointment_FinishInterview_GetAppointmentsList()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } },
            }.CreateAsync(Fixture);
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            //login
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var timezoneService = scope.GetService<ITimezoneService>();
                //start interview
                var api = scope.GetService<IInterviewerApi>();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                //check there are no appointments
                var appointments = await GetAppointmentsListAsync(scope);
                Assert.Empty(appointments);

                var aData = new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = null
                };

                //add appointment
                var response = await api.PutAppointmentAsync(aData, false);
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

                await api.Commands().CompleteInterviewAsync(Its.Appointment);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);

                var databaseQueries = scope.GetService<DataBaseQueries>();
                var surveyId = await databaseQueries.TryGetSurveyIdByProjectIdAsync(context.Company.Id, context.Surveys["S1"].ProjectId);

                await databaseQueries.AssignResourceToInterviewAsync(context.Company.Id, surveyId, context.Interviews["S1.I1"].Id, context.Persons["P1"].Id);

                appointments = await GetAppointmentsListAsync(scope);
                Assert.Single(appointments);

                var appointment = appointments[0];

                var timezoneId = await timezoneService.GetDefaultCallCenterTimezoneId(context.Company.Id);
                var timezone = await timezoneService.GetTimezoneInfo(context.Company.Id, timezoneId);
                var appointmentTimeInRespondentTimezone = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, appointmentDateTime);

                Assert.NotNull(appointment.AppointmentDateTimeForRespondent);
                CompareDates(appointmentTimeInRespondentTimezone, (DateTime)appointment.AppointmentDateTimeForRespondent);

                CompareDates(appointmentDateTime, appointment.AppointmentDateTime);

                Assert.Null(appointment.ExpirationDateTime);
                Assert.Equal(context.Interviews["S1.I1"].Id, appointment.InterviewId);
                Assert.False(appointment.OutsideShift);
                Assert.Equal(context.Surveys["S1"].ProjectId, appointment.ProjectId);
                Assert.Equal(timezone.DisplayName, appointment.TimezoneDisplayName);
            }
        }


        [Fact]
        public async Task EnableTimeZoneAdjustment_StartInterview_InsertAppointment_FinishInterview_GetAppointmentsList()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableAppointmentTimeZoneAdjustment", true }
                }
            }.CreateAsync(Fixture);
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            //login
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var timezoneService = scope.GetService<ITimezoneService>();
                //start interview
                var api = scope.GetService<IInterviewerApi>();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                //check there are no appointments
                var appointments = await GetAppointmentsListAsync(scope);
                Assert.Empty(appointments);

                var timezoneId = 3;
                await AddEuropeTimezoneIfNotExist(scope, context.Company.Id);

                var aData = new NewAppointmentData
                {
                    AppointmentDateTime = appointmentDateTime,
                    ExpirationDateTime = null,
                    TimeZoneId = timezoneId
                };

                //add appointment
                var response = await api.PutAppointmentAsync(aData, false);
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

                await api.Commands().CompleteInterviewAsync(Its.Appointment);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);

                var databaseQueries = scope.GetService<DataBaseQueries>();
                var surveyId = await databaseQueries.TryGetSurveyIdByProjectIdAsync(context.Company.Id, context.Surveys["S1"].ProjectId);

                await databaseQueries.AssignResourceToInterviewAsync(context.Company.Id, surveyId, context.Interviews["S1.I1"].Id, context.Persons["P1"].Id);

                appointments = await GetAppointmentsListAsync(scope);
                Assert.Single(appointments);

                var appointment = appointments[0];

                var timezone = await timezoneService.GetTimezoneInfo(context.Company.Id, timezoneId);
                var appointmentTimeInRespondentTimezone = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, appointmentDateTime);

                Assert.NotNull(appointment.AppointmentDateTimeForRespondent);
                CompareDates(appointmentTimeInRespondentTimezone, (DateTime)appointment.AppointmentDateTimeForRespondent);

                CompareDates(appointmentDateTime, appointment.AppointmentDateTime);

                Assert.Null(appointment.ExpirationDateTime);
                Assert.Equal(context.Interviews["S1.I1"].Id, appointment.InterviewId);
                Assert.False(appointment.OutsideShift);
                Assert.Equal(context.Surveys["S1"].ProjectId, appointment.ProjectId);
                Assert.Equal(timezone.DisplayName, appointment.TimezoneDisplayName);
            }
        }

        private void CompareDates(DateTime date1, DateTime date2)
        {
            Assert.Equal(date1.Date, date2.Date);
            Assert.Equal(date1.Hour, date2.Hour);
            Assert.Equal(date1.Minute, date2.Minute);
            Assert.Equal(date1.Second, date2.Second);
        }

        private async Task<AppointmentData> GetInterviewAppointmentAsync(IServiceScope scope)
        {
            var response = await scope.GetService<IInterviewerApi>().GetInterviewAppointmentAsync();
            Assert.NotNull(response);

            if (response.StatusCode == HttpStatusCode.NoContent)
                return null;

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var appointment = JsonSerializer.Deserialize<AppointmentData>(content, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new OperationDataJsonConverter() }
            });

            return appointment;
        }

        private async Task<List<AppointmentData>> GetAppointmentsListAsync(IServiceScope scope)
        {
            var response = await scope.GetService<IInterviewerApi>().GetAllAppointmentListAsync();
            Assert.NotNull(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var appointments = JsonSerializer.Deserialize<List<AppointmentData>>(content, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new OperationDataJsonConverter() }
            });

            return appointments;
        }

        private async Task AddEuropeTimezoneIfNotExist(IServiceScope scope, int companyId)
        {
            var timezones = await scope.GetService<IInterviewerApi>().GetTimezonesAsync();
            if (timezones.Any(x => x.Id == 3))
                return;
            using var connection = scope.GetService<ISqlConnectionProvider>().GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync("BvSpTimezone_Activate", commandType: System.Data.CommandType.StoredProcedure,
                param: new
                {
                    TzID = 3
                });
        }
    }
}