using Confirmit.NetCore.Cati.Framework.Common;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class TCPATests
    {
        private readonly ITestOutputHelper _outputHelper;

        public TCPATests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task DialTypeManual_SurveySelectionTaskChoice_ChoosePredictiveSurvey_StartInterviewWithManualDialType()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1", DialType = DialType.Manual } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent", DialType = DialType.Manual},
                            new Interview {Tag = "S1.I2", RespondentName = "TestRespondent2", DialType = DialType.Automatic}
                        },
                        DialingMode = DialingMode.Predictive
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        DialType = DialType.Manual
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).WaitAsync().EnableTelephonyAsync().WaitAsync();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].IsPredictive.Should().Be(false);

            var state = await console.GetStateAsync();
            var operation = state.Operation as InterviewingOperationData;
            Assert.Equal(context.Interviews["S1.I1"].Id, operation.InterviewId);
            state = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);
        }

        [Fact]
        public async Task AssistedDialType_WithTCPAEnabled_ForcesSurveyAssignmentTaskChoice()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[] { new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample } }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        DialType = DialType.Assisted,
                        TaskChoice = TaskChoiceMode.Automatic,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            // After login, task choice should be forced to SurveyAssignment and skip to SelectingSurvey
            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);
        }

        [Fact]
        public async Task AssistedDialType_WithTCPAEnabled_PreventsTaskChoiceChange()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[] { new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample } }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        DialType = DialType.Assisted,
                        TaskChoice = TaskChoiceMode.Automatic,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);
        }

        [Fact]
        public async Task AssistedDialType_WithTCPADisabled_NotPreventsTaskChoiceChange()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[] { new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample } }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        DialType = DialType.Assisted,
                        TaskChoice = TaskChoiceMode.Choice,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", false }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        }
        
        [Fact]
        public async Task AssistedDialType_WithTCPAEnabled_EnableTCPAFlagIsSet()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[]
                        {
                            new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample }
                        }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1", ProjectId = "p12346", DialingMode = DialingMode.Preview,
                        Interviews = new[] { new Interview { Tag = "S2.I1", ITS = (int)Its.FreshSample } }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        DialType = DialType.Assisted,
                        TaskChoice = TaskChoiceMode.Automatic,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);

            // EnableTCPA flag should be set so client can calculate filtering on the fly
            state.Settings.EnableTCPA.Should().BeTrue();
        }

        [Fact]
        public async Task AssistedDialType_WithTCPAEnabled_SwitchToAutomatic_RestoresOriginalTaskChoice()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[]
                        {
                            new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample }
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        TaskChoice = TaskChoiceMode.Manual,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", true },
                    { "Console.ManualDialTypeSelection", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            // Login - with ManualDialTypeSelection, starts at dial type selection
            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);

            // Select Assisted dial type - should force SurveyAssignment and go directly to SelectingSurvey
            state = await console.SelectDialTypeAsync(DialType.Assisted).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);

            // Use UpdateSelectTaskChoiceIntent to go back to dial type selection
            state = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);

            // Switch to Automatic dial type - original task choice (Manual) should be restored
            // and we should go to task choice selection (not forced to SurveyAssignment)
            state = await console.SelectDialTypeAsync(DialType.Automatic).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        }

        [Fact]
        public async Task NonAssistedDialType_WithTCPAEnabled_DoesNotForceSurveyAssignment()
        {
            var services = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", ProjectId = "p12345", DialingMode = DialingMode.Predictive,
                        Interviews = new[] { new Interview { Tag = "S1.I1", ITS = (int)Its.FreshSample } }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "PersonName", Password = "CorrectPassword",
                        DialType = DialType.Automatic,
                        TaskChoice = TaskChoiceMode.Automatic,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableTCPA", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            // Automatic dial type with TCPA should NOT force SurveyAssignment
            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        }

    }
}
