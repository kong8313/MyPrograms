using System.Collections.Generic;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class LoginTests
    {
        private readonly Dictionary<string, object> _testSettings = new Dictionary<string, object>
        {
            {"Console.ShowRedialButtonSetting", true},

            {"Toggle.BBCC.EnableCallTransfer", false},

            {"Toggle.EnableInternalTransfer", false},

            {"Toggle.EnableExternalTransfer", false},

            {"Console.EnablePreviousPageToolbarButton", false},

            {"Console.EnableNextPageToolbarButton", false},

            {"Console.EnableAppointmentToolbarButton", false},

            {"Console.EnableRedoToolbarButton", false},

            {"Console.EnableFastForwardToolbarButton", false},

            {"Console.EnableRedialToolbarButton", false},

            {"Console.EnableInternalCallTransferToolbarButton", false},

            {"Console.EnableExternalCallTransferToolbarButton", false},

            {"Console.EnableHangUpToolbarButton", false},

            {"Console.EnableLogoutAfterFinishToolbarButton", false},

            {"Console.EnableTerminateToolbarButton", false},

            {"Console.EnableTakeBreakToolbarButton", false},

            {"Console.EnableChangeTaskChoiceToolbarButton", false},

            {"Console.EnableAppointmensListToolbarButton", false},

            {"Console.EnableRefreshToolbarButton", false},

            {"Console.EnableLogoutToolbarButton", false},

            {"Console.EnableRedialNewNumberRedialDialogAbility", false},

            {"Console.EnableAbilityToCreateAppointmensOutsideOfThePermittedShiftTimes", false},

            {"Console.EnableAbilityToCancelDial", true},

            {"Console.EnableLogoutFromErrorAndWaitingScreen", true},

            {"Toggle.BBCC.EnableScriptErrorsLogging", true},

            {"Console.NormalConnectionThresholdMs", 1500},

            {"Console.GoodConnectionThresholdMs", 500},

            { "AccountLocking.Enabled", true },

            { "AccountLocking.MaxFailedLoginAttempts", 2 },

            { "AccountLocking.MaxFailedLoginAttemptsForced", 3 },

            { "Console.EnableMessageFormToolbarButton", true },

            { "Console.EnableTwoWayMessaging", true },

            { "Console.EnableAppointmentTimeZoneAdjustment", true },

            { "Console.EnableAutomaticScrolling", true }
    };

        private readonly ITestOutputHelper _outputHelper;

        public LoginTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task Login_TelephonyIsUnavailableAndTaskChoiceManual_SelectInterviewOperationIsActivated()
        {
            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person() { Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.Manual, DialType = DialType.Manual, Password = "CorrectPassword" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var person = context.Persons["P1"];

            await console.LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();

            Assert.Equal(context.Company.Id, state.Person.CompanyId);
            Assert.Equal(person.Id, state.Person.PersonId);
            Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);
            Assert.Equal(person.Data.Name, state.Person.Name);
            Assert.Equal(person.Data.TaskChoice, state.Person.TaskChoice);
            Assert.Equal(person.Data.DialType, state.Person.DialType);

            var history = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, person.Id);
            Assert.NotNull(history);
            Assert.True(history.Id > 0);
            Assert.Equal(context.Company.Id, history.CompanyId);
            Assert.Equal(person.Id, history.InterviewerId);
            Assert.False(history.LogoutTime.HasValue);
        }

        [Fact]
        public async Task Login_ReloginWithSameStationId_WarningAboutMultipleLogin()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } },
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync(stationId: "D100001L").WaitAsync()
                                .LoginAsync(stationId: "D100001L").WaitAsync()
                                .GetStateAsync();
            Assert.Equal(MessageCode.MultiLoginNotification, state.Message?.Message);
        }

        [Fact]
        public async Task Login_ReloginWithAnotherStationId_WarningAboutMultipleLoginWithAnotherStationId()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } },
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync(stationId: "D101111L").WaitAsync()
                .LoginAsync(stationId: "D102222L").WaitAsync()
                .GetStateAsync();
            Assert.Equal(MessageCode.ReloginWithAnotherStationId, state.Message?.Message);
        }

        [Fact]
        public async Task StartInterview_TelephonyIsUnavailable_InterviewingOperationIsActivated()
        {
            var context = new TestData()
            {
                Surveys = new[] { new Survey()
                {
                    Tag="S1",
                    Interviews = new[]{new Interview() { Tag="S1.I1"} }
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();

            Assert.Equal(OperationType.Interviewing, (await console.GetStateAsync()).Operation.Type);

            var person = context.Persons["P1"];
            var history = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, person.Id);
            Assert.NotNull(history);
            Assert.True(history.Id > 0);
            Assert.Equal(context.Company.Id, history.CompanyId);
            Assert.Equal(person.Id, history.InterviewerId);
            Assert.False(history.LogoutTime.HasValue);
        }

        [Fact]
        public async Task SetPendingLogout_InterviewingProcess_ContinueInterviewing()
        {
            var context = new TestData()
            {
                Surveys = new[] { new Survey()
                {
                    Tag="S1",
                    Interviews = new[]{new Interview() { Tag="S1.I1"} }
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().SetPendingLogoutAsync().WaitAsync();

            Assert.Equal(OperationType.Interviewing, (await console.GetStateAsync()).Operation.Type);
            Assert.True((await console.GetStateAsync()).Intents.Logout);
        }

        [Fact]
        public async Task SetPendingLogout_LookupInterviewInProcess_ContinueInterviewingAfterSuccessfulLookup()
        {
            var context = new TestData()
            {
                Surveys = new[] { new Survey()
                {
                    Tag="S1",
                    Interviews = new[]{new Interview() { Tag="S1.I1"} }
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            console.Tasks.BeforeTriggers.Add("InterviewLookup", (name) => console.SetPendingLogoutAsync());

            await console.LoginAsync().WaitAsync();

            Assert.Equal(OperationType.Interviewing, (await console.GetStateAsync()).Operation.Type);
            Assert.True((await console.GetStateAsync()).Intents.Logout);
        }

        [Fact]
        public async Task LoginWithSurveyAssignment_AutomaticSurveyClosed_ConfirmLogout_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[] { new Survey()
                {
                    Open = false,
                    Tag="S1",
                    Interviews = new[]{new Interview() { Tag="S1.I1"} },
                    Name = "SurveyName"
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.SurveyIsClosed);
                operation.Message.Parameters.Should().Contain("surveyName", "SurveyName");
                operation.Message.Parameters.Should().Contain("projectId", context.Surveys["S1"].ProjectId);
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.Logout });
            });

            var consoleData = await console.GetStateAsync();

            consoleData = await console.ConfirmAsync(ConfirmOption.Logout).WaitAsync().GetStateAsync();

            Assert.Null(consoleData);
        }

        [Fact]
        public async Task Login_SystemSettingsInConsoleStateAreCorrect()
        {
            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "Test" }
                },
                SystemSettings = _testSettings
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();

            var state = await console.GetInternalStateAsync();

            AssertSystemSettings(state.Settings);
        }

        [Fact]
        public async Task LoginAfterImproperLogout_MessageShown_ImproperLogoutFlagCleared()
        {
            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "Test" }
                },
                SystemSettings = _testSettings
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var personService = console.ServiceProvider.GetLocalService<MemoryPersonQueries>();

            personService.SetImproperLogoutFlag(context.Company.Id, context.Persons["P1"].Id);

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(MessageCode.ImproperLogout, state.Message?.Message);

            Assert.False(personService.GetImproperLogoutFlag(state.Person.CompanyId, state.Person.PersonId));
        }

        [Fact]
        public async Task IfAccountLockingEnabled_LockAccountAccordingMaxFailedLoginAttempts()
        {
            // Failed logins before lock set to 2

            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "Test"}
                },
                SystemSettings = _testSettings
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var personService = console.ServiceProvider.GetLocalService<MemoryPersonQueries>();

            var state = await console.LoginAsync("Incorrect password", "").WaitAsync().GetStateAsync();

            Assert.Null(state);

            var person = await personService.TryGetByIdAsync(context.Company.Id, context.Persons["P1"].Id);

            Assert.False(person.IsLocked);

            state = await console.LoginAsync("Incorrect password", "").WaitAsync().GetStateAsync();

            Assert.Null(state);

            Assert.True(person.IsLocked);
        }

        [Fact]
        public async Task IfAccountLockingDisabled_LockAccountAccordingMaxFailedLoginAttemptsForced()
        {
            // Failed logins before lock set to 3
            _testSettings["AccountLocking.Enabled"] = false;

            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "Test"}
                },
                SystemSettings = _testSettings
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var personService = console.ServiceProvider.GetLocalService<MemoryPersonQueries>();

            ConsoleData state;
            var person = await personService.TryGetByIdAsync(context.Company.Id, context.Persons["P1"].Id);

            for (var i = 0; i < 2; i++)
            {
                state = await console.LoginAsync("Incorrect password", "").WaitAsync().GetStateAsync();

                Assert.Null(state);

                Assert.False(person.IsLocked);
            }

            state = await console.LoginAsync("Incorrect password", "").WaitAsync().GetStateAsync();

            Assert.Null(state);

            Assert.True(person.IsLocked);
        }

        private void AssertSystemSettings(CatiInterviewer.WorkflowEngine.State.Settings settings)
        {
            Assert.Equal(_testSettings["Console.ShowRedialButtonSetting"], settings.ShowRedialButton);
            Assert.Equal(_testSettings["Toggle.BBCC.EnableCallTransfer"], settings.EnableCallTransfer);
            Assert.Equal(_testSettings["Toggle.EnableInternalTransfer"], settings.EnableInternalTransfer);
            Assert.Equal(_testSettings["Toggle.EnableExternalTransfer"], settings.EnableExternalTransfer);
            Assert.Equal(_testSettings["Console.EnablePreviousPageToolbarButton"], settings.EnablePreviousPageToolbarButton);
            Assert.Equal(_testSettings["Console.EnableNextPageToolbarButton"], settings.EnableNextPageToolbarButton);
            Assert.Equal(_testSettings["Console.EnableAppointmentToolbarButton"], settings.EnableAppointmentToolbarButton);
            Assert.Equal(_testSettings["Console.EnableRedoToolbarButton"], settings.EnableRedoToolbarButton);
            Assert.Equal(_testSettings["Console.EnableFastForwardToolbarButton"], settings.EnableFastForwardToolbarButton);
            Assert.Equal(_testSettings["Console.EnableRedialToolbarButton"], settings.EnableRedialToolbarButton);
            Assert.Equal(_testSettings["Console.EnableInternalCallTransferToolbarButton"], settings.EnableInternalCallTransferButton);
            Assert.Equal(_testSettings["Console.EnableExternalCallTransferToolbarButton"], settings.EnableExternalCallTransferButton);
            Assert.Equal(_testSettings["Console.EnableHangUpToolbarButton"], settings.EnableHangUpToolbarButton);
            Assert.Equal(_testSettings["Console.EnableLogoutAfterFinishToolbarButton"], settings.EnableLogoutAfterFinishToolbarButton);
            Assert.Equal(_testSettings["Console.EnableTerminateToolbarButton"], settings.EnableTerminateToolbarButton);
            Assert.Equal(_testSettings["Console.EnableTakeBreakToolbarButton"], settings.EnableTakeBreakToolbarButton);
            Assert.Equal(_testSettings["Console.EnableChangeTaskChoiceToolbarButton"], settings.EnableChangeTaskChoiceToolbarButton);
            Assert.Equal(_testSettings["Console.EnableAppointmensListToolbarButton"], settings.EnableAppointmentsListToolbarButton);
            Assert.Equal(_testSettings["Console.EnableRefreshToolbarButton"], settings.EnableRefreshToolbarButton);
            Assert.Equal(_testSettings["Console.EnableLogoutToolbarButton"], settings.EnableLogoutToolbarButton);
            Assert.Equal(_testSettings["Console.EnableRedialNewNumberRedialDialogAbility"], settings.EnableRedialNewNumberRedialDialogAbility);
            Assert.Equal(_testSettings["Console.EnableAbilityToCreateAppointmensOutsideOfThePermittedShiftTimes"], settings.EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes);
            Assert.Equal(_testSettings["Console.EnableAbilityToCancelDial"], settings.EnableAbilityToCancelDial);
            Assert.Equal(_testSettings["Console.EnableLogoutFromErrorAndWaitingScreen"], settings.EnableLogoutFromErrorAndWaitingScreen);
            Assert.Equal(_testSettings["Console.EnableMessageFormToolbarButton"], settings.EnableMessaging);
            Assert.Equal(_testSettings["Console.EnableTwoWayMessaging"], settings.EnableTwoWayMessaging);
            Assert.Equal(_testSettings["Console.GoodConnectionThresholdMs"], settings.GoodConnectionThresholdMs);
            Assert.Equal(_testSettings["Console.NormalConnectionThresholdMs"], settings.NormalConnectionThresholdMs);
            Assert.Equal(_testSettings["Console.EnableAppointmentTimeZoneAdjustment"], settings.EnableAppointmentTimeZoneAdjustment);
            Assert.Equal(_testSettings["Console.EnableAutomaticScrolling"], settings.EnableAutomaticScrolling);
        }
    }
}
