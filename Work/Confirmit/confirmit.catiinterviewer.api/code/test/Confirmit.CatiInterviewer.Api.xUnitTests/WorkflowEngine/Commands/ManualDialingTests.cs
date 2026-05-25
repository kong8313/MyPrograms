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
    public class ManualDialingTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public ManualDialingTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task InterviewerWithCellphoneDialType_AutomaticSurvey_DialtypeShouldBeChangedToPreview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", DialType = DialType.Manual } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Automatic, Interviews = new[] { new Interview { Tag = "S1.I1", DialType = DialType.Manual } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", DialType = DialType.Manual } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
                x.Operation.Should().BeNull();
            });

            await console.DialAsync("555-55-55").WaitAsync().CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }
    }
}
