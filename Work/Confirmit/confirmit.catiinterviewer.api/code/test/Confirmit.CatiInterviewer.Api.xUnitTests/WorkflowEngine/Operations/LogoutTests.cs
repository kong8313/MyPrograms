using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class LogoutTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public LogoutTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task SetPendingLogout_IntentSet()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", Interviews = new[]
                        {
                            new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1",  Password = "CorrectPassword"
                    }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.UtcNow = DateTime.Today;

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.False(state.Intents.Logout);

            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.True(state.Intents.Logout);

            console.Time.Shift(TimeSpan.FromMinutes(20));
            state = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            var person = context.Persons["P1"];
            var history = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, person.Id);
            Assert.NotNull(history);
            Assert.True(history.Id > 0);
            Assert.Equal(context.Company.Id, history.CompanyId);
            Assert.Equal(person.Id, history.InterviewerId);
            Assert.Equal(DateTime.Today, history.LoginTime);
            Assert.True(history.LogoutTime.HasValue);
            Assert.Equal(DateTime.Today + TimeSpan.FromMinutes(20), history.LogoutTime);
        }

        [Fact]
        public async Task DeletePendingLogout_IntentDeleted()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", Interviews = new[]
                        {
                            new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Password = "CorrectPassword"
                    }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.False(state.Intents.Logout);

            state = await console.SetPendingLogoutAsync().GetStateAsync();
            Assert.True(state.Intents.Logout);

            state = await console.DeletePendingLogoutAsync().GetStateAsync();
            Assert.False(state.Intents.Logout);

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
        public async Task Logout_PersonIsLoggedInWithDialer_PersonIsLoggedOutFromDialer()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Logout.Init());

            await console.LoginAsync().WaitAsync<ConfiguringTelephonyOperationData>().EnableTelephonyAsync("12345").WaitAsync<InterviewingOperationData>();

            dialer.Login.History.Count.Should().Be(1);

            await console.SetPendingLogoutAsync().WaitAsync().CompleteInterviewAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LogoutFromDialer);
                });

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDOUT);

            (await console.WaitAsync().GetStateAsync()).Should().BeNull();

            dialer.Logout.History.Count.Should().Be(1);
            dialer.Logout.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Logout.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Logout.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Logout.History[0].IsPredictive.Should().BeFalse();
        }

        [Fact]
        public async Task Logout_PersonIsNotLoggedInWithDialer_PersonIsNotLoggedOutFromDialer()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Logout.Init());

            await console.LoginAsync().WaitAsync<ConfiguringTelephonyOperationData>().DisableTelephonyAsync().WaitAsync<InterviewingOperationData>();
            (await console.SetPendingLogoutAsync().WaitAsync().CompleteInterviewAsync().WaitAsync().GetStateAsync()).Should().BeNull();

            dialer.Login.History.Count.Should().Be(0);
            dialer.Logout.History.Count.Should().Be(0);
        }

        [Fact]
        public async Task Logout_StopAudioMonitoring_NotifySupervisor()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var dialer = services.GetDialerSimulator().Configure(x => x.Logout.Init());
            var console = services.GetConsole("P1");

            await console.LoginAsync().WaitAsync<ConfiguringTelephonyOperationData>().EnableTelephonyAsync("12345").WaitAsync<InterviewingOperationData>();
            var monitoringQueries = services.GetService<IMonitoringQueries>() as MemoryMonitoringQueries;
            //add monitoring record
            monitoringQueries.MonitoringRecords.Add(new PersonMonitoring() { IsWebMonitoring = true, PersonId = context.Persons["P1"].Id });
            
            var audioMonitoringQueries = services.GetService<IAudioMonitoringQueries>() as MemoryAudioMonitoringQueries;
            //add audio monitoring record
            audioMonitoringQueries.MonitoringSessionId = "session id";

            var supervisorService = (services.GetService<IMultimodeServiceFactory>() as MemoryMultimodeServiceFactory).MemorySupervisorService;
            var messageBrokerService = services.GetService<IMessageBrokerService>() as MemoryMessageBrokerService;

            await console.SetPendingLogoutAsync().WaitAsync().CompleteInterviewAsync();

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDOUT);

            (await console.WaitAsync().GetStateAsync()).Should().BeNull();

            Assert.Single(messageBrokerService.SentMessages);
            Assert.Equal($"AudioMonitoringStatusChanged: {context.Company.Id}, {context.Persons["P1"].Id}", messageBrokerService.SentMessages[0]);

            Assert.Single(supervisorService.CalledMethods);
            Assert.Equal("StopMonitor", supervisorService.CalledMethods[0]);
        }
    }
}
