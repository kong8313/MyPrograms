using System;
using System.Linq;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Controllers
{
    public class AppointmentControllerTest
    {
        public AppointmentControllerTest(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task InsertAppointment_UpdateAppointment_Ok()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1"},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<NoContentResult>(insertResult);

            //check inserted
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var appointment = getResult?.Value as AppointmentData;
            Assert.NotNull(appointment);

            Assert.Equal(appointmentDateTime.Date, appointment.AppointmentDateTime.Date);
            Assert.Equal(appointmentDateTime.Hour, appointment.AppointmentDateTime.Hour);
            Assert.Equal(appointmentDateTime.Minute, appointment.AppointmentDateTime.Minute);
            Assert.Equal(appointmentDateTime.Second, appointment.AppointmentDateTime.Second);

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(appointmentDateTime, operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);

            //update appointment to new time
            appointmentDateTime = appointmentDateTime.AddDays(1);
            var updateResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(updateResult);
            Assert.IsType<NoContentResult>(updateResult);

            //check updated
            getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            appointment = getResult?.Value as AppointmentData;
            Assert.NotNull(appointment);

            Assert.Equal(appointmentDateTime.Date, appointment.AppointmentDateTime.Date);
            Assert.Equal(appointmentDateTime.Hour, appointment.AppointmentDateTime.Hour);
            Assert.Equal(appointmentDateTime.Minute, appointment.AppointmentDateTime.Minute);
            Assert.Equal(appointmentDateTime.Second, appointment.AppointmentDateTime.Second);

            state = await serviceProvider.GetConsole("P1").GetStateAsync();
            operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(appointmentDateTime, operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);
        }

        [Fact]
        public async Task UpdateExistedAppointment_Ok()
        {
            var oldAppointmentDateTime = DateTime.UtcNow.AddDays(1);
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1",
                                Appointment = new Appointment{ContactName = "old ContactName", Time = oldAppointmentDateTime}},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //check existed
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAndInterviewAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            var dbAppointment = dbAppoints.Single();
            Assert.NotNull(dbAppointment);

            Assert.Equal(oldAppointmentDateTime.Date, dbAppointment.Time.Date);
            Assert.Equal(oldAppointmentDateTime.Hour, dbAppointment.Time.Hour);
            Assert.Equal(oldAppointmentDateTime.Minute, dbAppointment.Time.Minute);
            Assert.Equal(oldAppointmentDateTime.Second, dbAppointment.Time.Second);
            Assert.Equal("old ContactName", dbAppointment.ContactName);

            //update appointment to new time
            var newAppointmentDateTime = oldAppointmentDateTime.AddDays(1);
            var updateResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = newAppointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(updateResult);
            Assert.IsType<NoContentResult>(updateResult);

            //check updated
            dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAndInterviewAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            dbAppointment = dbAppoints.Single();
            Assert.NotNull(dbAppointment);

            Assert.Equal(newAppointmentDateTime.Date, dbAppointment.Time.Date);
            Assert.Equal(newAppointmentDateTime.Hour, dbAppointment.Time.Hour);
            Assert.Equal(newAppointmentDateTime.Minute, dbAppointment.Time.Minute);
            Assert.Equal(newAppointmentDateTime.Second, dbAppointment.Time.Second);
        }

        [Fact]
        public async Task InsertAppointment_UserIsNotLoggedIn_UnauthorizedResult()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1"},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample, TimeZoneId = "16"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            var serviceProvider = context.InitializeServices(_outputHelper);
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.IsType<UnauthorizedResult>(insertResult);
            Assert.NotNull(insertResult);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAndInterviewAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.False(dbAppoints.Any());
        }

        [Fact]
        public async Task InsertAppointment_NoInterview_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            var message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InterviewNotFound, message);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);
            Assert.False(dbAppoints.Any());
        }

        [Fact]
        public async Task InsertAppointment_TimeNotIShift_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();
            var managementFactory = (MemoryMultimodeServiceFactory)serviceProvider.GetLocalService<IMultimodeServiceFactory>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            managementFactory.MultimodeManagementInstance.GetTimeInShiftHandler = (timezoneId, dateTime) => dateTime > appointmentDateTime.AddDays(1);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            var message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.IsNotInShift, message);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);
            Assert.False(dbAppoints.Any());

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;
            Assert.Null(operation.Appointment);
        }

        [Fact]
        public async Task InsertAppointment_InvalidAppointmentDateTime_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();
            serviceProvider.GetService<FrozenTimeService>().UtcNow = DateTime.UtcNow;

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            var message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InvalidAppointmentDateTime, message);

            //insert appointment
            var appointmentDateTime = DateTime.UtcNow.AddDays(-1);
            insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InvalidAppointmentDateTime, message);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);
            Assert.False(dbAppoints.Any());

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;
            Assert.Null(operation.Appointment);
        }

        [Fact]
        public async Task InsertAppointment_InvalidExpirationDateTime_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var appointmentDateTime = DateTime.UtcNow.AddDays(2);
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = DateTime.MinValue,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            var message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InvalidExpirationDateTime, message);

            //insert appointment
            var expirationDateTime = appointmentDateTime.AddDays(-1);
            insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = expirationDateTime,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InvalidExpirationDateTime, message);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);
            Assert.False(dbAppoints.Any());

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;
            Assert.Null(operation.Appointment);
        }

        [Fact]
        public async Task InsertAppointment_TimezoneNotSpecified_Ok()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<NoContentResult>(insertResult);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);

            var dbAppointment = dbAppoints.Single();
            Assert.NotNull(dbAppointment);

            Assert.Equal(appointmentDateTime.Date, dbAppointment.Time.Date);
            Assert.Equal(appointmentDateTime.Hour, dbAppointment.Time.Hour);
            Assert.Equal(appointmentDateTime.Minute, dbAppointment.Time.Minute);
            Assert.Equal(appointmentDateTime.Second, dbAppointment.Time.Second);

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(appointmentDateTime, operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);
        }

        [Fact]
        public async Task InsertAppointment_TimezoneNotSpecified_TimeNotIShift_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");
            var appointmentQueries = serviceProvider.GetLocalService<IAppointmentQueries>();
            var managementFactory = (MemoryMultimodeServiceFactory)serviceProvider.GetLocalService<IMultimodeServiceFactory>();

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;
            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            managementFactory.MultimodeManagementInstance.GetTimeInShiftHandler = (timezoneId, dateTime) => dateTime > appointmentDateTime.AddDays(1);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<BadRequestObjectResult>(insertResult);
            var message = ((insertResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.IsNotInShift, message);

            //check inserted
            var dbAppoints =
                await ((MemoryAppointmentQueries)appointmentQueries).GetByProjectAsync(context.Company.Id,
                    context.Surveys["S1"].ProjectId);
            Assert.False(dbAppoints.Any());

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;
            Assert.Null(operation.Appointment);
        }

        [Fact]
        public async Task InsertAppointment_DateInOtherTimezone_Ok()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();
            var appointmentDateTime = DateTime.Parse("2120-02-10T17:29:12.513+1200");

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<NoContentResult>(insertResult);

            //check inserted
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var appointment = getResult?.Value as AppointmentData;
            Assert.NotNull(appointment);

            var utcDateTime = appointmentDateTime.ToUniversalTime();
            Assert.Equal(utcDateTime.Date, appointment.AppointmentDateTime.Date);
            Assert.Equal(utcDateTime.Hour, appointment.AppointmentDateTime.Hour);
            Assert.Equal(utcDateTime.Minute, appointment.AppointmentDateTime.Minute);
            Assert.Equal(utcDateTime.Second, appointment.AppointmentDateTime.Second);

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(utcDateTime, operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);
        }

        [Fact]
        public async Task InsertAppointment_SetTimezone_Ok()
        {
            var timezones = new List<TimeZoneData>() { 
                new TimeZoneData { Id = 2, Name = "(GMT+02:00) Athens, Bucharest", Bias = 120 },
                new TimeZoneData { Id = 5, Name = "(GMT - 05:00) Eastern Time(United States)", Bias = -300 } 
            };
            var respondentTimeDifference = new TimeSpan(0, 3, 0);
            var respondentTimezone = TimeZoneInfo.CreateCustomTimeZone("Eastern Standard Time",
                        new TimeSpan(-5, 0, 0),
                        " (GMT-05:00) Eastern Time (United States)",
                        "Eastern Standard Time");
            var defaultCallCenterTimezone = TimeZoneInfo.CreateCustomTimeZone("GTB Standard Time",
                        new TimeSpan(2, 0, 0),
                        " (GMT+02:00) Athens, Bucharest",
                        "GTB Standard Time"); ;
            var defaultCallCenterTimezoneId = 8;

            Dictionary<string, object> _testSettings = new Dictionary<string, object>
        {
            { "Console.EnableAppointmentTimeZoneAdjustment", true }
        };
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                    {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                SystemSettings = _testSettings
            }.Create();


            var appointmentDateTime = DateTime.UtcNow.AddDays(1);

            var serviceProvider = context.InitializeServices(_outputHelper);


            var timezoneService = serviceProvider.GetService<FrozenTimezoneService>();

            timezoneService.DifferenceFromUtc = respondentTimeDifference;
            timezoneService.DefaultCallCenterTimezoneId = defaultCallCenterTimezoneId;
            timezoneService.TimeZoneInfo = respondentTimezone;
            timezoneService.TimeZoneInfoForCallCenterTimezone = defaultCallCenterTimezone;

            var timezoneQueries = serviceProvider.GetLocalService<FrozenITimezoneQueries>();
            timezoneQueries.ActiveTimeZones = timezones;

            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //insert appointment
            var insertResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime,
                ExpirationDateTime = null,
                TimeZoneId = timezones[0].Id,
            }, false));

            Assert.NotNull(insertResult);
            Assert.IsType<NoContentResult>(insertResult);

            //check inserted
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var appointment = getResult?.Value as AppointmentData;
            Assert.NotNull(appointment);

            Assert.Equal(appointmentDateTime.Date, appointment.AppointmentDateTime.Date);
            Assert.Equal(appointmentDateTime.Hour, appointment.AppointmentDateTime.Hour);
            Assert.Equal(appointmentDateTime.Minute, appointment.AppointmentDateTime.Minute);
            Assert.Equal(appointmentDateTime.Second, appointment.AppointmentDateTime.Second);

            Assert.Equal((int)respondentTimeDifference.TotalMinutes, appointment.TimezoneDifference);
            Assert.Equal(timezones[0].Id, appointment.TimeZoneId);

            var state = await serviceProvider.GetConsole("P1").GetStateAsync();
            var operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(appointmentDateTime, operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);

            //update appointment
            var updateResult = (await appointmentController.InsertOrUpdateAppointment(new NewAppointmentData
            {
                AppointmentDateTime = appointmentDateTime.AddDays(1),
                ExpirationDateTime = null,
                TimeZoneId = timezones[1].Id,
                TimezoneDifference = timezones[1].Bias,
            }, false));

            Assert.NotNull(updateResult);
            Assert.IsType<NoContentResult>(updateResult);

            //check inserted
            var getUpdateResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var updatedAppointment = getUpdateResult?.Value as AppointmentData;
            Assert.NotNull(updatedAppointment);

            Assert.Equal(appointmentDateTime.AddDays(1).Date, updatedAppointment.AppointmentDateTime.Date);
            Assert.Equal(appointmentDateTime.Hour, updatedAppointment.AppointmentDateTime.Hour);
            Assert.Equal(appointmentDateTime.Minute, updatedAppointment.AppointmentDateTime.Minute);
            Assert.Equal(appointmentDateTime.Second, updatedAppointment.AppointmentDateTime.Second);

            Assert.Equal(timezones[1].Id, updatedAppointment.TimeZoneId);
            Assert.Equal((int)respondentTimeDifference.TotalMinutes, updatedAppointment.TimezoneDifference);

            state = await serviceProvider.GetConsole("P1").GetStateAsync();
            operation = (InterviewingOperationData)state.Operation;

            Assert.Equal(context.Surveys["S1"].ProjectId, operation.Appointment.ProjectId);
            Assert.Equal(appointmentDateTime.AddDays(1), operation.Appointment.AppointmentDateTime);
            Assert.NotEqual(0, operation.Appointment.Id);
        }

        [Fact]
        public async Task GetAppointment_AppointmentExists_Ok()
        {
            var oldAppointmentDateTime = DateTime.UtcNow.AddDays(1);
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1",
                                Appointment = new Appointment{ContactName = "old ContactName", Time = oldAppointmentDateTime}},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //check existed
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var appointment = getResult?.Value as AppointmentData;
            Assert.NotNull(appointment);
            Assert.Equal(oldAppointmentDateTime.Date, appointment.AppointmentDateTime.Date);
            Assert.Equal(oldAppointmentDateTime.Hour, appointment.AppointmentDateTime.Hour);
            Assert.Equal(oldAppointmentDateTime.Minute, appointment.AppointmentDateTime.Minute);
            Assert.Equal(oldAppointmentDateTime.Second, appointment.AppointmentDateTime.Second);
        }

        [Fact]
        public async Task GetAppointment_NoAppointment_Null_Ok()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = "1"},
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //check existed
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(200, getResult?.StatusCode);

            var appointment = getResult?.Value as AppointmentData;
            Assert.Null(appointment);
        }

        [Fact]
        public async Task GetAppointment_NoInterview_BadRequest()
        {
            var context = new TestData
            {
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var appointmentController = serviceProvider.GetAuthorizedService<AppointmentController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            //get appointment
            var getResult = (await appointmentController.GetInterviewAppointment()).Result as ObjectResult;
            Assert.Equal(400, getResult?.StatusCode);

            var message = ((getResult as BadRequestObjectResult)?.Value as MessageData)?.Message;
            Assert.NotNull(message);
            Assert.Equal(MessageCode.InterviewNotFound, message);
        }
    }
}
