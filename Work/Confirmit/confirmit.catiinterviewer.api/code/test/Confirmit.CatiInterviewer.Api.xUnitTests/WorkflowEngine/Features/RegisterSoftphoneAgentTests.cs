using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using FluentAssertions;
using MultimideManagmentService;
using System.Collections.Generic;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class RegisterSoftphoneAgentTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public RegisterSoftphoneAgentTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task RegisterAgentWorksCorrectlyWithUserLoggedIn()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = true } }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().SoftphoneClientLoginResultCommandAsync(true).WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Empty((state.Operation as ConfiguringTelephonyOperationData).ExtensionNumber);

            Assert.NotNull(state.SoftphoneClient);
            Assert.Equal(registerAgentOutcome.frontendUrl, state.SoftphoneClient.FrontendUrl);
            Assert.Equal(registerAgentOutcome.login, state.SoftphoneClient.Login);
            Assert.Equal(registerAgentOutcome.password, state.SoftphoneClient.Password);

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(1);

            await console.EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
        }

        [Fact]
        public async Task ClientRegistered_LoginSoftphoneFails_InterviewDelivered()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = true } }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                extension = "extension",
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().SoftphoneClientLoginResultCommandAsync(false).WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Empty((state.Operation as ConfiguringTelephonyOperationData).ExtensionNumber);
            Assert.NotNull(state.SoftphoneClient);

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(1);

            await console.EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
        }

        [Fact]
        public async Task SettingDisabled_NoClientRegistered()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = true } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableSoftphoneIntegration", false },
                }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                extension = "extension",
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();

            Assert.Null(state.SoftphoneClient);
        }

        [Fact]
        public async Task PersonSSODisabled_NoClientRegistered()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = false } }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                extension = "extension",
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();

            Assert.Null(state.SoftphoneClient);
        }

        [Fact]
        public async Task RegisterClientReturnsError_InterviewDelivered()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = true } }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.UnknownError,
                extension = "extension",
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(1);

            var state = await console.GetStateAsync();

            Assert.Null(state.SoftphoneClient);
        }
        
        [Fact]
        public async Task RegisterAgentIsRecalledAfterChangingDialType()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", DialType =  DialType.Automatic, Id = 1}, new Dialer() { Tag = "D2", DialType =  DialType.Manual, Id = 2 } },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } } },
                    new Survey { Tag = "S2", DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S2.I1" } } }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic, IsSSOEnabled = true } },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Console.ManualDialTypeSelection", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var registerAgentOutcome = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                login = "login",
                password = "password",
                frontendUrl = "frontendurl",
                host = "host"
            };
            var registerAgentOutcome2 = new Telephony_RegisterAgentSoftphoneResponse()
            {
                Telephony_RegisterAgentSoftphoneResult = (int)DialerErrorCode.Success,
                login = "login2",
                password = "password2",
                frontendUrl = "frontendurl2",
                host = "host2"
            };

            var dialer = services.GetDialerSimulator().Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
        
            await console.SelectDialTypeAsync(DialType.Automatic).WaitAsync();
            state = await console.SoftphoneClientLoginResultCommandAsync(true).WaitAsync().GetStateAsync();

            Assert.NotNull(state.SoftphoneClient);
            Assert.Equal(registerAgentOutcome.frontendUrl, state.SoftphoneClient.FrontendUrl);
            Assert.Equal(registerAgentOutcome.login, state.SoftphoneClient.Login);
            Assert.Equal(registerAgentOutcome.password, state.SoftphoneClient.Password);

            dialer.RegisterAgentSoftphone.History.Count.Should().Be(1);

            await console.EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();
            state = await console.CompleteInterviewAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingDialType, state.Operation.Type);
            await console.SelectDialTypeAsync(DialType.Automatic).WaitAsync();
            state = await console.GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);;
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().CompleteInterviewAsync();
            
            dialer.RegisterAgentSoftphone.History.Count.Should().Be(1);
            dialer.Configure(x => x.RegisterAgentSoftphone.Init((s, a) => Task.FromResult(registerAgentOutcome2)));
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();;
            await console.SelectDialTypeAsync(DialType.Manual).WaitAsync();
            state = await console.SoftphoneClientLoginResultCommandAsync(true).WaitAsync().GetStateAsync();
            Assert.Empty((state.Operation as ConfiguringTelephonyOperationData).ExtensionNumber);
            Assert.NotNull(state.SoftphoneClient);
            Assert.Equal(registerAgentOutcome2.frontendUrl, state.SoftphoneClient.FrontendUrl);
            Assert.Equal(registerAgentOutcome2.login, state.SoftphoneClient.Login);
            Assert.Equal(registerAgentOutcome2.password, state.SoftphoneClient.Password);
            dialer.RegisterAgentSoftphone.History.Count.Should().Be(2);
        }
    }
}
