using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class PreviewDialingTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public PreviewDialingTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task CompletePreviewInterview_SurveyIsPreviewAndDialWasNotPerformed_CompleteCallIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitInterviewAsync("S1.I1").CompleteInterviewAsync().WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task CompletePreviewInterview_CompleteInterviewWithCustomCode_CorrectCustomStatusNameExpected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitInterviewAsync("S1.I1").CompleteInterviewAsync(33).WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(33);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Custom3");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task CompletePreviewInterview_SurveyIsAutomaticAndDialWasNotPerformed_CompleteCallIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", DialingMode = DialingMode.Preview, TelephoneNumber = "111-222-333"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitInterviewAsync("S1.I1").CompleteInterviewAsync().WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task CompletePreviewInterview_SurveyIsPredicitveAndDialWasNotPerformed_CompleteCallIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", DialingMode = DialingMode.Preview, TelephoneNumber = "111-222-333"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync();

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1").CompleteInterviewAsync().WaitAsync();

            dialer.CompletePreview.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task CompletePreviewInterviewInManualTaskChoice_SurveyIsPredicitveAndDialWasNotPerformed_CompleteCallIsNotCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Preview, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1", DialingMode = DialingMode.Predictive, ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",TaskChoicePermissions = TaskChoicePermissions.Manual
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectInterviewAsync("S1.I1").EnableTelephonyAsync().WaitInterviewAsync("S1.I1").CompleteInterviewAsync().WaitAsync();

            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");

            await console.SelectInterviewAsync("S2.I1").WaitAsync().ConfirmAsync(ConfirmOption.ContinueWithoutDialer).WaitInterviewAsync("S2.I1").CompleteInterviewAsync().WaitAsync();

            //check count of CompleteCall again to ensure that we don't have new calls  
            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task CompleteInboundPreviewInterview_SurveyIsPredicitveAndDialWasPerformed_CompleteCallIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Preview, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "11-22-33"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",TaskChoicePermissions = TaskChoicePermissions.Automatic
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync().WaitInterviewAsync("S1.I1").DialAsync("111").CompleteInterviewAsync();

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
        }

        [Fact]
        public async Task CompleteInboundPreviewInterview_SurveyIsPredicitveAndDialWasNotPerformed_CompleteCallIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Preview, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "11-22-33"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",TaskChoicePermissions = TaskChoicePermissions.Automatic
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync().WaitInterviewAsync("S1.I1").CompleteInterviewAsync();

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(0);
            dialer.DropInboundCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
        }
    }
}
