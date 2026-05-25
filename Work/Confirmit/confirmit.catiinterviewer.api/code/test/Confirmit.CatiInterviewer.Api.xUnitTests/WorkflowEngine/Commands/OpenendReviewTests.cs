using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class OpenendReviewTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public OpenendReviewTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task OpenendReview_InterviewStarted_Ok()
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
                        },
                        Languages = new[]
                        {
                            new Language { Id = 1, Name = "English", IsDefault = true },
                            new Language { Id = 2, Name = "Russian", IsDefault = false }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            //login
            await console.LoginAsync().WaitAsync();

            //pre check
            var state = await console.GetStateAsync();
            var operation = state.Operation as InterviewingOperationData;
            var oldUrl = operation?.InterviewUrl;

            Assert.NotNull(operation);
            Assert.Equal(OperationType.Interviewing, operation.Type);
            Assert.False(operation.Reviewing);

            //send OpenendReview command
            await console.OpenendReviewAsync();

            //check
            operation = (await console.GetStateAsync()).Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(OperationType.Interviewing, operation.Type);
            Assert.NotEqual(oldUrl, operation.InterviewUrl);
            Assert.Contains("__reviewing=1", operation.InterviewUrl);
            Assert.Contains("l=1", operation.InterviewUrl);
            Assert.True(operation.Reviewing);
        }

        [Fact]
        public async Task Manual_InterviewWithoutDial_OpenendReview_HangupNotCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Manual, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().WaitInterviewAsync("S1.I1");

            await console.OpenendReviewAsync().WaitAsync();

            var dialer = services.GetDialerSimulator();
            dialer.Hangup.History.Count.Should().Be(0);
        }

        [Fact]
        public async Task Preview_Dial_OpenendReview_HangupCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.OpenendReviewAsync().WaitAsync();

            var dialer = services.GetDialerSimulator();
            dialer.Hangup.History.Count.Should().Be(1);
            var args = dialer.Hangup.History[0];
            var survey = console.Context.Surveys["S1"].Data;

            args.DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            args.CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            args.AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
        }

        [Fact]
        public async Task Preview_Dial_Hangup_OpenendReview_HangupNotCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.HangupAsync().WaitAsync();

            var dialer = services.GetDialerSimulator();
            dialer.Hangup.History.Count.Should().Be(1);

            await console.OpenendReviewAsync().WaitAsync();
            dialer.Hangup.History.Count.Should().Be(1);
        }

    }
}
