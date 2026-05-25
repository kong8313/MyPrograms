using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Collections.Generic;
using System.Text;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class DetectTelephonyConfigurationTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public DetectTelephonyConfigurationTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task StartInterview_TelephonyConfigured_EditTelephonyConfigurationOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>(operation =>
                {
                    Assert.Equal("", operation.ExtensionNumber);
                    Assert.True(operation.IsExtensionNumberEditable);
                    operation.StationId.Should().Be("");
                });
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredWithoutAllowToEditExtensionNumber_EditTelephonyConfigurationOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1", IsDynamicExtensionNumberAllowedForRemoteAgents = false } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync(stationId: "D00012").WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>(operation =>
           {
               operation.ExtensionNumber.Should().Be("12");
               operation.IsExtensionNumberEditable.Should().BeFalse();
               operation.StationId.Should().Be("D00012");
           });
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredButWhereIsnotOpenedAssignedSurveys_EditTelephonyConfigurationOperationIsSkipped()
        {
            var context = new TestData
            {
                Surveys = new[] {
                    new Survey() { Tag = "S1", Assigns = "P1", Open = false},
                    new Survey() { Tag = "S2"},
                },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync(stationId: "D00012").WaitAsync().CheckOperationAsync<NoCallsOperationData>();
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredBySurveyButCannotBeUsed_NoCalls()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsActive = false } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByStationIdButDialerIdDeactivated_ConfirmOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1", IsActive = false } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync("D0001").WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.ConfiguredDialerIdIsntActivated);
                operation.Message.Parameters.Should().Contain("dialerId", context.Dialers["D1"].Id.ToString());
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout });
            });
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByCallCenterButDialerIdDeactivated_ConfirmOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1", IsActive = false } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, CallCenter = CallCenter.Default.Tag } },
                CallCenters = new[] { new CallCenter() { Tag = CallCenter.Default.Tag, Dialer = "D1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.ConfiguredDialerIdIsntActivated);
                operation.Message.Parameters.Should().Contain("dialerId", context.Dialers["D1"].Id.ToString());
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout });
            });
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByTaskChoiceWitchIsnotSupported_ConfirmOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1", SupportedPersonModes = "CampaignAssignment" } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.ConfiguredDialerIdDoesNotSupportTaskChoice);
                operation.Message.Parameters.Should().Contain("dialerId", context.Dialers["D1"].Id.ToString());
                operation.Message.Parameters.Should().Contain("taskChoice", TaskChoiceMode.Automatic.ToString());
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout });
            });
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByDialerWithOtherDialType_ConfirmOperationIsStarted()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, DialType = DialType.Manual } },
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync("D0001").WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.ConfiguredDialerIdDoesnotMatchInterviewerDialType);
                operation.Message.Parameters.Should().Contain("dialerId", context.Dialers["D1"].Id.ToString());
                operation.Message.Parameters.Should().Contain("dialerDialType", DialType.Automatic.ToString());
                operation.Message.Parameters.Should().Contain("interviewerDialType", DialType.Manual.ToString());
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout });
            });
        }

        [Fact]
        public async Task TryToStartInterviewWithNonActiveDialer_LogoutFromErrorScreen_CompleteInterviewAndLogout()
        {
            var context = new TestData()
            {
                Dialers = new[] { new Dialer { Tag = "D1", IsActive = false, IsConnected = true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        DialingMode = DialingMode.Automatic,
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "User1", TaskChoice = TaskChoiceMode.Manual, Password = "Password1"
                    }
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var surveyId = context.Surveys["S1"].SurveyId;
            var interviewId = context.Interviews["S1.I1"].Id;
            var call = console.CallQueries.GetCallEntity(surveyId, interviewId);
            Assert.Equal(CallState.Scheduled, call.CallState);

            await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();

            consoleData = await console.ConfirmAsync(ConfirmOption.Logout).WaitAsync().GetStateAsync();
            Assert.Null(consoleData);

            console.CallQueries.GetCallEntity(surveyId, interviewId);

            Assert.Equal(CallState.Scheduled, call.CallState);
        }

        [Fact]
        public async Task StartInterviewWithNonActiveDialer_Retry_DialerErrorConfirmationAgain()
        {
            var context = new TestData()
            {
                Dialers = new[] { new Dialer { Tag = "D1", IsActive = false, IsConnected = true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        DialingMode = DialingMode.Automatic,
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "User1", TaskChoice = TaskChoiceMode.Choice, Password = "Password1", TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Automatic, AutomaticSurvey = "S1"
                    }
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingTaskChoice, consoleData.Operation.Type);

            consoleData = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Confirm, consoleData.Operation.Type);

            consoleData = await console.ConfirmAsync(ConfirmOption.Retry).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Confirm, consoleData.Operation.Type);
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByDialersWithDifferentDialTypes_DialerSelectedCorrectly()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1,P2" } },
                Dialers = new[] { 
                    new Dialer() { Tag = "D1", DialType = DialType.Manual, Id = 1 }, 
                    new Dialer() { Tag = "D2", DialType = DialType.Automatic, Id = 2 } 
                },
                Persons = new[] { 
                    new Person { Tag = "P1", Name = "Person1", TaskChoice = TaskChoiceMode.Automatic, DialType = DialType.Manual }, 
                    new Person { Tag = "P2", Name = "Person2", TaskChoice = TaskChoiceMode.Automatic, DialType = DialType.Automatic } 
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D1,D2" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>();

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);

            console = services.GetConsole("P2");
            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>();

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(2);
            dialer.Login.History[1].DialerId.Should().Be(context.Dialers["D2"].Id);
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredByDialersWithOneInactive_DialerSelectedCorrectly()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] {
                    new Dialer() { Tag = "D1", DialType = DialType.Automatic, Id = 1, IsActive = false },
                    new Dialer() { Tag = "D2", DialType = DialType.Automatic, Id = 2 }
                },
                Persons = new[] {
                    new Person { Tag = "P1", Name = "Person1", TaskChoice = TaskChoiceMode.Automatic, DialType = DialType.Automatic },
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D1,D2" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>();

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D2"].Id);
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredBySurveyWithDialersSpecified_DialerSelectedCorrectly()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] {
                    new Dialer() { Tag = "D1", DialType = DialType.Automatic, Id = 1 },
                    new Dialer() { Tag = "D2", DialType = DialType.Automatic, Id = 2 },
                    new Dialer() { Tag = "D3", DialType = DialType.Automatic, Id = 3 }
                },
                Persons = new[] {
                    new Person { Tag = "P1", Name = "Person1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", DialType = DialType.Automatic },
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D2,D3" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>();

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D2"].Id);
        }

        [Fact]
        public async Task StartInterview_TelephonyConfiguredBySurveyWithDialersSpecified_StationDialerIdIgnored()
        {
            var context = new TestData
            {
                Surveys = new[] { new Survey() { Tag = "S1", Assigns = "P1" } },
                Dialers = new[] {
                    new Dialer() { Tag = "D1", DialType = DialType.Automatic, Id = 1 },
                    new Dialer() { Tag = "D2", DialType = DialType.Automatic, Id = 2 },
                    new Dialer() { Tag = "D3", DialType = DialType.Automatic, Id = 3 }
                },
                Persons = new[] {
                    new Person { Tag = "P1", Name = "Person1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", DialType = DialType.Automatic },
                },
                CallCenters = new[] { new CallCenter { Tag = CallCenter.Default.Tag, Dialer = "D2,D3" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync("D0000").WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>();

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D2"].Id);
        }
    }
}
