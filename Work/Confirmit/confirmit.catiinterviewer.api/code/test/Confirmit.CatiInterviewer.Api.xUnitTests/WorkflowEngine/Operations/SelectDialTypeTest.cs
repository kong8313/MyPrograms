using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Net;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations;

public class SelectDialTypeTest
{
    private readonly ITestOutputHelper _outputHelper;

    public SelectDialTypeTest(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }
    
    [Fact]
    public async Task CanLogoutFromDialTypeSelection_If_ManualDialTypeSelection_Is_Enabled()
    {
        var context = new TestData()
        {
            Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                    new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                }
            }},
            Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.ManualDialTypeSelection", true }
            }
        }.Create();

        var console = context.InitializeServices(_outputHelper).GetConsole("P1");

        var state = await console.LoginAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
        Assert.Null(state);
    }

    [Fact]
    public async Task CanSelectDialTypes_If_ManualDialTypeSelection_Is_Enabled()
    {
        var context = new TestData()
        {
            Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                    new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                }
            }},
            Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.ManualDialTypeSelection", true }
            }
        }.Create();

        var console = context.InitializeServices(_outputHelper).GetConsole("P1");

        var state = await console.LoginAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
        state = await console.SelectDialTypeAsync(DialType.Automatic).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        Assert.Equal(DialType.Automatic, state.Person.DialType);
        
        //Return back to dial type selection
        Assert.True(state.Commands.Exists(x => x.Name == "ReturnFromTaskChoice"));
        state = await console.ReturnFromTaskChoiceAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
        state = await console.SelectDialTypeAsync(DialType.Manual).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        Assert.Equal(DialType.Manual, state.Person.DialType);
        
        state = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();

        Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);

        state = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
    }
    
    [Fact]
    public async Task SelectingCellPhone_With_EnforceManualSelectionForCellPhonePerson_Skips_TaskChoice()
    {
        var context = new TestData()
        {
            Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                    new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                }
            }},
            Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.ManualDialTypeSelection", true },
                { "Console.EnforceManualSelectionForCellPhonePerson", true }
            }
        }.Create();

        var console = context.InitializeServices(_outputHelper).GetConsole("P1");

        var state = await console.LoginAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
        state = await console.SelectDialTypeAsync(DialType.Manual).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);
        state = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
    }
    
    [Fact]
    public async Task SelectingCellPhone_With_EnforceManualSelectionForCellPhonePerson_ChangesAutomaticToManual()
    {
        var context = new TestData()
        {
            Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                    new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                }
            }},
            Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Automatic} },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.ManualDialTypeSelection", true },
                { "Console.EnforceManualSelectionForCellPhonePerson", true }
            }
        }.Create();

        var console = context.InitializeServices(_outputHelper).GetConsole("P1");

        var state = await console.LoginAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
        state = await console.SelectDialTypeAsync(DialType.Manual).WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);
    }
    
    [Fact]
    public async Task ChangeDialTypes_DialerRelogined()
    {
        var context = new TestData
        {
            Dialers = new[] { new Dialer() { Tag = "D1", DialType =  DialType.Automatic, Id = 1}, new Dialer() { Tag = "D2", DialType =  DialType.Manual, Id = 2 } },
            Surveys = new[]
            {
                new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } } },
                new Survey { Tag = "S2", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S2.I1" } } }
            },
            Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.ManualDialTypeSelection", true }
            }
        }.Create();
    
        var services = context.InitializeServices(_outputHelper);
        var console = services.GetConsole("P1");
        var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

        var state = await console.LoginAsync().WaitAsync().GetStateAsync();
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
        await console.SelectDialTypeAsync(DialType.Automatic).WaitAsync().GetStateAsync();

        await console.EnableTelephonyAsync("123extNum").WaitAsync()
            .CheckOperationAsync<SimpleOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Waiting);
                x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
            });
        
        await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

        await console.WaitInterviewAsync("S1.I1");
        dialer.Login.History.Count.Should().Be(1);
        dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
        dialer.Logout.History.Count.Should().Be(0);
        
        await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();
        state = await console.CompleteInterviewAsync().GetStateAsync();
        
        Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        await console.SelectDialTypeAsync(DialType.Manual).WaitAsync();
        await console.EnableTelephonyAsync("123extNum").WaitAsync()
            .CheckOperationAsync<SimpleOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Waiting);
                x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
            });
        dialer.Logout.History.Count.Should().Be(1);
        dialer.Logout.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
        dialer.Login.History[1].DialerId.Should().Be(context.Dialers["D2"].Id);
    }
}
