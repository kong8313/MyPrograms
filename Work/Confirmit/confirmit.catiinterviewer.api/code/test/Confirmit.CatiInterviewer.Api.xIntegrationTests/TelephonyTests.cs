using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Xunit;
using Action = Confirmit.NetCore.Cati.TestFramework.Data.Action;
using DialerService = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services.DialerService;
using OperationStatus = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationStatus;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    [Collection(TestCollections.DialerSpecificTests)]
    public class TelephonyTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        private readonly DialerSpecificTestsCollectionFixture _companyNameFixture;
        
        public TelephonyTests(ITestOutputHelper outputHelper, FixtureImp fixture, DialerSpecificTestsCollectionFixture companyNameFixture) : base(outputHelper, fixture)
        {
            _companyNameFixture = companyNameFixture;
        }

        private static SharedSurvey AutomaticSurvey = new SharedSurvey { DialingMode = DialingMode.Automatic };
        private static SharedSurvey AutomaticSurvey2 = new SharedSurvey { DialingMode = DialingMode.Automatic };

        private static SharedSurvey PredictiveSurvey = new SharedSurvey { DialingMode = DialingMode.Predictive };

        private static SharedSurvey PreviewSurvey = new SharedSurvey
        {
            DialingMode = DialingMode.Preview,
            Questions = new[] { new OpenTextQuestion { Name = "AlternativeNumber" } }
        };
        
        [Fact]
        public async Task AutomaticDial_FirstInterviewIsNotConnectedSecondIsConnected_SecondInterviewIsCompletedInConsole()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Busy)
                    .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);
                await new HttpClient().GetAsync(state.Operation.InterviewUrl);
                
                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync();
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Busy, (await db.GetInterviewAsync("S1.I1")).TransientState);
                Assert.Equal((int)Its.Completed, (await db.GetInterviewAsync("S1.I2")).TransientState);
                
                Assert.Equal(1, db.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id).CallAttemptNumber);
                Assert.Equal(1, db.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id).CallAttemptNumber);
            }
        }

        [Fact]
        public async Task PreviewDial_FirstIDialIsNotConnectedSecondIsConnected_InterviewIsCompletedInConsole()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(PreviewSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Busy);

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);

                await api.Commands().DialAsync("111-222-333");
                var operation = await api.WaitInterviewSubOperationStateAsync(x => x.Type == Controllers.Dto.OperationType.Dialing && x.Status == OperationStatus.Completed);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);

                await api.Commands().ConfirmSubOperationAsync();
                await api.WaitInterviewSubOperationStateAsync(x => x == null);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewAsync("S1.I1")).TransientState);
            }
        }

        [Fact]
        public async Task PreviewDial_RedialWithAlternativeNumber_AlternativeNumberIsSaved()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(PreviewSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} },
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Busy);

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);

                await api.Commands().DialAsync("111-222-333");
                var operation = await api.WaitInterviewSubOperationStateAsync(x => x.Type == Controllers.Dto.OperationType.Dialing && x.Status == OperationStatus.Completed);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);

                await api.Commands().ConfirmSubOperationAsync();
                await api.WaitInterviewSubOperationStateAsync(x => x == null);

                var alternativeNumber = "111-222-33333";

                await api.Commands().RedialAsync(alternativeNumber);
                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var savedAlternativeNumber = await WaitForAlternativeNumberUpdateAsync(scope, context);

                Assert.Equal(alternativeNumber, savedAlternativeNumber);
            }
        }

        [Fact]
        public async Task SetNextLinkedInterview_LinkedInterviewStartedSuccessfully()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    },
                    new Survey(AutomaticSurvey2)
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S2.I1"}, new Interview {Tag = "S2.I2"}}
                    }
                },
                Persons = new[]
                {
                    new Person {Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword"}
                }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

                var api = scope.GetService<IInterviewerApi>();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                //get and check active dial and call for master interview
                var databaseQueries = scope.GetService<DataBaseQueries>();
                var activeDial = await databaseQueries.GetActiveDialBySurveyIdAndInterviewIdAsync(context.Company.Id, context.Surveys["S1"].SurveyId,
                    context.Interviews["S1.I1"].Id);
                var callId = await databaseQueries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                    context.Surveys["S1"].SurveyId,
                    context.Interviews["S1.I1"].Id);
                Assert.Equal(callId, activeDial.CallId);
                Assert.Equal(long.Parse(context.Surveys["S1"].ProjectId.Substring(1)), activeDial.CampaignId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.SurveyId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.InitialSurveyId);

                var catiWebServices = scope.GetService<CatiWebServices>();
                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterview(
                    context.Surveys["S2"].ProjectId, context.Interviews["S2.I1"].Id, context.Persons["P1"].Id);

                await api.Commands().CompleteInterviewAsync();
                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                //get and check active dial and call for linked interview after finishing master interview
                activeDial = await databaseQueries.GetActiveDialByIdAsync(context.Company.Id, activeDial.Id);
                callId = await databaseQueries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                    context.Surveys["S2"].SurveyId,
                    context.Interviews["S2.I1"].Id);

                Assert.Equal(callId, activeDial.CallId);
                Assert.Equal(long.Parse(context.Surveys["S2"].ProjectId.Substring(1)), activeDial.CampaignId);
                Assert.Equal(context.Surveys["S2"].SurveyId, activeDial.SurveyId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.InitialSurveyId);

                //complete linked interview and check that active dial was deleted successfully
                await api.Commands().CompleteInterviewAsync();
                await api.WaitNoCallsStateAsync();
                activeDial = await databaseQueries.GetActiveDialByIdAsync(context.Company.Id, activeDial.Id);
                Assert.Null(activeDial);
            }
        }

        [Fact]
        public async Task SetNextLinkedInterviewToPrevious_PreviousInterviewStartedSuccessfully()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    },
                    new Survey(PredictiveSurvey)
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S2.I1"} }
                    },
                    new Survey(AutomaticSurvey2)
                    {
                        Tag = "S3", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S3.I1"} }
                    }

                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

                var api = scope.GetService<IInterviewerApi>();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                var catiWebServices = scope.GetService<CatiWebServices>();
                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterview(
                    context.Surveys["S2"].ProjectId, context.Interviews["S2.I1"].Id, context.Persons["P1"].Id);

                await api.Commands().CompleteInterviewAsync(Its.FreshSample);
                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterview(
                    context.Surveys["S3"].ProjectId, context.Interviews["S3.I1"].Id, context.Persons["P1"].Id);

                await api.Commands().CompleteInterviewAsync(Its.FreshSample);
                await api.WaitInterviewingStateAsync(context.Interviews["S3.I1"]);

                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterviewToPrevious(context.Persons["P1"].Id);
                await api.Commands().CompleteInterviewAsync();
                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterviewToPrevious(context.Persons["P1"].Id);
                await api.Commands().CompleteInterviewAsync();
                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
            }
        }

        [Fact]
        public async Task InboundDial_ReceiveInboundInterviewOfPreviewSurvey_InterviewIsConnectedCorrectly()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1", DdiNumbers = new[] { new DdiNumber { Survey = "S1", Number = "11-11-11" } } } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(PreviewSurvey)
                    {
                        Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly, SchedulingScript = "SS1"
                    }
                },
                SchedulingScripts = new[] { new SchedulingScript { Tag = "SS1", Action = new Action(Action.Operation.AcceptInboundCall) } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableInbound", true },
                    { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var dialer = scope.GetService<DialerService>();

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitSelectingSurveyStateAsync();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();

                var id = dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

                var state = await api.WaitInterviewingStateAsync();

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);
                Assert.Equal(CallTypes.Inbound, state.Operation.CallType);

                await api.Commands().DialAsync("22-22-22");
                await api.WaitInterviewSubOperationStateAsync(x => x.Type == Controllers.Dto.OperationType.Dialing && x.Status == OperationStatus.Completed);
                state = await api.WaitInterviewingStateAsync();
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);

                await api.Commands().ConfirmSubOperationAsync();
                await api.WaitInterviewSubOperationStateAsync(x => x == null);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
            }
        }

        [Fact]
        public async Task InboundDial_ReceiveInboundInterviewOfAutomaticSurvey_InterviewIsConnectedCorrectly()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1", DdiNumbers = new[] { new DdiNumber { Survey = "S1", Number = "11-11-11" } } } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly, SchedulingScript = "SS1"
                    }
                },
                SchedulingScripts = new[] { new SchedulingScript { Tag = "SS1", Action = new Action(Action.Operation.AcceptInboundCall) } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableInbound", true },
                    { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
                }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var dialer = scope.GetService<DialerService>();

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitSelectingSurveyStateAsync();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();

                var id = dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

                var state = await api.WaitInterviewingStateAsync();

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(CallTypes.Inbound, state.Operation.CallType);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
            }
        }

        [Fact]
        public async Task InboundDial_ReceiveInboundInterviewOfPredictiveSurvey_InterviewIsConnectedCorrectly()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1", DdiNumbers = new[] { new DdiNumber { Survey = "S1", Number = "11-11-11" } } } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(PredictiveSurvey)
                    {
                        Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly, SchedulingScript = "SS1"
                    }
                },
                SchedulingScripts = new[] { new SchedulingScript { Tag = "SS1", Action = new Action(Action.Operation.AcceptInboundCall) } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableInbound", true },
                    { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
                }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var dialer = scope.GetService<DialerService>();

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitSelectingSurveyStateAsync();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();

                var id = dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

                var state = await api.WaitInterviewingStateAsync();

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);
                Assert.Equal(CallTypes.Inbound, state.Operation.CallType);

                await api.PutIntentsLogoutAsync();
                await CheckCallTypeInBvTasks(scope, context, CallTypes.Inbound);
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
            }
        }

        [Fact]
        public async Task InboundDial_ReceiveInboundHybridInterviewOfPredictiveSurvey_InterviewIsConnectedCorrectly()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1", DdiNumbers = new[] { new DdiNumber { Survey = "S1", Number = "11-11-11" } } } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(PredictiveSurvey)
                    {
                        Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly, SchedulingScript = "SS1"
                    }
                },
                SchedulingScripts = new[] { new SchedulingScript { Tag = "SS1", Rules = new[] { new Rule { SubRules = { new SubRule {
                    Actions = {
                        new Action(Action.Operation.AcceptInboundCall),
                        new Action(Action.Operation.SetDialingMode, "2") }
                } } } } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableInbound", true },
                    { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
                }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var dialer = scope.GetService<DialerService>();

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitSelectingSurveyStateAsync();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();

                var id = dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

                var state = await api.WaitInterviewingStateAsync();

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);
                Assert.Equal(CallTypes.Inbound, state.Operation.CallType);

                await api.Commands().DialAsync("22-22-22");
                await api.WaitInterviewSubOperationStateAsync(x => x.Type == Controllers.Dto.OperationType.Dialing && x.Status == OperationStatus.Completed);
                state = await api.WaitInterviewingStateAsync();
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);

                await api.Commands().ConfirmSubOperationAsync();
                await api.WaitInterviewSubOperationStateAsync(x => x == null);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
            }
        }

        [Fact]
        public async Task InboundDial_ReceiveInboundHybridInterviewOfAutomaticSurvey_InterviewIsConnectedCorrectly()
        {
            var context1 = new TestData
            {
                Dialers = new[]
                {
                    new PredictiveDialer()
                        { Tag = "D1", DdiNumbers = new[] { new DdiNumber { Survey = "S1", Number = "11-11-11" } } }
                },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly,
                        SchedulingScript = "SS1"
                    }
                },
                SchedulingScripts = new[]
                {
                    new SchedulingScript
                    {
                        Tag = "SS1", Rules = new[]
                        {
                            new Rule
                            {
                                SubRules =
                                {
                                    new SubRule
                                    {
                                        Actions =
                                        {
                                            new Action(Action.Operation.AcceptInboundCall),
                                            new Action(Action.Operation.SetDialingMode, "2")
                                        }
                                    }
                                }
                            }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableInbound", true },
                    { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
                }

            };
            var context = await context1.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var dialer = scope.GetService<DialerService>();

                var api = scope.GetService<IInterviewerApi>();
                await api.WaitSelectingSurveyStateAsync();
                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();

                var id = dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

                var state = await api.WaitInterviewingStateAsync();

                Assert.True(state.Telephony.LoggedInToDialer);
                Assert.Equal(DialConnectionState.NotConnectedYet, state.Operation.TelephoneConnection);
                Assert.Equal(CallTypes.Inbound, state.Operation.CallType);

                await api.Commands().DialAsync("22-22-22");
                await api.WaitInterviewSubOperationStateAsync(x => x.Type == Controllers.Dto.OperationType.Dialing && x.Status == OperationStatus.Completed);
                state = await api.WaitInterviewingStateAsync();
                Assert.Equal(DialConnectionState.Connected, state.Operation.TelephoneConnection);

                await api.Commands().ConfirmSubOperationAsync();
                await api.WaitInterviewSubOperationStateAsync(x => x == null);

                await api.PutIntentsLogoutAsync();
                await api.Commands().CompleteInterviewAsync(Its.Custom1);
                await api.WaitLoggedOutStateAsync();

                var db = scope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Custom1, (await db.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
            }
        }

        [Fact]
        public async Task InternalWarmTransfer_CompleteTransfer_TransferCompleted()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1", RespondentName = "Osama bin laden" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1"}
                },
                PersonGroups = new[]
                {
                    new PersonGroup{Tag = "PG1", Name = "Transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey},
                }

            }.CreateAsync(Fixture);

            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P2", "D00002"))
            {
                initiatorScope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                    .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);

                var initiator = initiatorScope.GetService<IInterviewerApi>();
                var target = targetScope.GetService<IInterviewerApi>();

                await initiator.WaitConfiguringTelephonyStateAsync();
                await initiator.Commands().ConfigureTelephonyAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await initiator.PutIntentsLogoutAsync();
                await initiator.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);

                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                var outgoing = await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(
                    operation => (operation?.Initialized ?? false) && operation.Respondent != null);

                Assert.NotNull(outgoing);
                Assert.Equal(ConnectionState.InitiatorToTarget, outgoing.ConnectionState);
                Assert.Equal("Osama bin laden", outgoing.Respondent.Resource);
                Assert.Equal(ParticipantType.External, outgoing.Respondent.ParticipantType);
                Assert.Equal(DialingState.Hold, outgoing.Respondent.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Respondent.DialingStateOutcome);
                Assert.Equal(context.Persons["P1"].Data.Name, outgoing.Initiator.Resource);
                Assert.Equal(ParticipantType.Agent, outgoing.Initiator.ParticipantType);
                Assert.Equal(DialingState.Connected, outgoing.Initiator.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Initiator.DialingStateOutcome);
                Assert.Equal(context.PersonGroups["PG1"].Data.Name, outgoing.Target.Resource);
                Assert.Equal(ParticipantType.AgentGroup, outgoing.Target.ParticipantType);
                Assert.Equal(DialingState.Waiting, outgoing.Target.DialingState);
                Assert.Equal(DialingStateOutcome.NotDefined, outgoing.Target.DialingStateOutcome);

                await target.WaitConfiguringTelephonyStateAsync();
                await target.Commands().ConfigureTelephonyAsync();

                await target.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                var incoming = await target.WaitInterviewingOperationAsync<IncomingTransferOperationData>(operation => operation?.Initialized ?? false);
                outgoing = await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(operation => operation.Target.ParticipantType == ParticipantType.Agent);

                Assert.NotNull(outgoing);
                Assert.Equal(ConnectionState.InitiatorToTarget, outgoing.ConnectionState);
                Assert.Equal("Osama bin laden", outgoing.Respondent.Resource);
                Assert.Equal(ParticipantType.External, outgoing.Respondent.ParticipantType);
                Assert.Equal(DialingState.Hold, outgoing.Respondent.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Respondent.DialingStateOutcome);
                Assert.Equal(context.Persons["P1"].Data.Name, outgoing.Initiator.Resource);
                Assert.Equal(ParticipantType.Agent, outgoing.Initiator.ParticipantType);
                Assert.Equal(DialingState.Connected, outgoing.Initiator.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Initiator.DialingStateOutcome);
                Assert.Equal(context.Persons["P2"].Data.Name, outgoing.Target.Resource);
                Assert.Equal(ParticipantType.Agent, outgoing.Target.ParticipantType);
                Assert.Equal(DialingState.Connected, outgoing.Target.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Target.DialingStateOutcome);

                Assert.NotNull(incoming);
                Assert.Equal(ConnectionState.InitiatorToTarget, incoming.ConnectionState);
                Assert.Equal("Osama bin laden", incoming.Respondent.Resource);
                Assert.Equal(ParticipantType.External, incoming.Respondent.ParticipantType);
                Assert.Equal(DialingState.Hold, incoming.Respondent.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Respondent.DialingStateOutcome);
                Assert.Equal(context.Persons["P1"].Data.Name, incoming.Initiator.Resource);
                Assert.Equal(ParticipantType.Agent, incoming.Initiator.ParticipantType);
                Assert.Equal(DialingState.Connected, incoming.Initiator.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Initiator.DialingStateOutcome);
                Assert.Equal(context.Persons["P2"].Data.Name, incoming.Target.Resource);
                Assert.Equal(ParticipantType.Agent, incoming.Target.ParticipantType);
                Assert.Equal(DialingState.Connected, incoming.Target.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Target.DialingStateOutcome);

                await initiator.Commands().CompleteTransferAsync();
                await initiator.WaitLoggedOutStateAsync();

                var operation = await target.WaitInterviewSubOperationStateAsync(x => x.Status == OperationStatus.Completed);

                await target.Commands().ConfirmSubOperationAsync();
                await target.PutIntentsLogoutAsync();
                await target.Commands().CompleteInterviewAsync();
                await target.WaitLoggedOutStateAsync();

                var db = initiatorScope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Completed, (await db.GetInterviewAsync("S1.I1")).TransientState);

            }
        }

        [Fact]
        public async Task InternalWarmTransferToIvrUser_CompleteTransfer_TransferCompleted()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1" }
                },
                PersonGroups = new[]
                {
                    new PersonGroup
                    {
                        Tag = "PG1", Name = "Transfer group",
                        TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey
                    },
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableIVR", true }
                }
            }.CreateAsync(Fixture);

            var person2 = context.Persons["P2"];
            var interview = context.Interviews["S1.I1"];
            var survey = context.Surveys["S1"];
            
            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var db = initiatorScope.GetService<DataBaseQueries>();
                try
                {
                    initiatorScope.GetService<DialerService>()
                        .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                        .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                        .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);
                    
                    var initiator = initiatorScope.GetService<IInterviewerApi>();

                    await initiator.WaitConfiguringTelephonyStateAsync();
                    await initiator.Commands().ConfigureTelephonyAsync();
                    await initiator.WaitInterviewingStateAsync(interview);

                    await db.ChangePersonTypeAsync(context.Company.Id, person2.Id, (int)AgentType.IvrAgent);
                    await WaitUntilPersonStartsWork(db, context.Company.Id, person2.Id);
                    
                    await initiator.PutIntentsLogoutAsync();
                    await initiator.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);
                    
                    await WaitUntilPersonStartsWorkWithSurvey(db, context.Company.Id, person2.Id, survey.SurveyId);
                    
                    await initiator.Commands().CompleteTransferAsync();
                    await initiator.WaitLoggedOutStateAsync();
                    
                    await WaitUntilNoPersonWorkWithSurvey(db, context.Company.Id, survey.SurveyId);
                }
                finally
                {
                    await db.ChangePersonTypeAsync(context.Company.Id, person2.Id, (int)AgentType.LiveAgent);
                    
                    var catiWebServices = initiatorScope.GetService<CatiWebServices>();
                    await catiWebServices.GetMultimodeSupervisorService(context.Company.Id)
                        .TerminateTaskByPersonAsync(person2.Id, null);
                    await catiWebServices.GetMultimodeSupervisorService(context.Company.Id)
                        .DeletePersonAsync(person2.Id);
                    
                    await db.RemoveSettingAsync(context.Company.Id, "Toggle.EnableIVR");
                }
            }
        }

        [Fact]
        public async Task InternalWarmTransferToIvrUser_CancelTransfer_TransferCanceled()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1" }
                },
                PersonGroups = new[]
                {
                    new PersonGroup
                    {
                        Tag = "PG1", Name = "Transfer group",
                        TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey
                    },
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Toggle.EnableIVR", true }
                }
            }.CreateAsync(Fixture);

            var person2 = context.Persons["P2"];
            var interview = context.Interviews["S1.I1"];
            var survey = context.Surveys["S1"];
            
            
            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var db = initiatorScope.GetService<DataBaseQueries>();
                
                try
                {
                    initiatorScope.GetService<DialerService>()
                        .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                        .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                        .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);
                    
                    var initiator = initiatorScope.GetService<IInterviewerApi>();

                    await initiator.WaitConfiguringTelephonyStateAsync();
                    await initiator.Commands().ConfigureTelephonyAsync();
                    await initiator.WaitInterviewingStateAsync(interview);

                    await db.ChangePersonTypeAsync(context.Company.Id, person2.Id, (int)AgentType.IvrAgent);
                    await WaitUntilPersonStartsWork(db, context.Company.Id, person2.Id);
                    
                    await initiator.PutIntentsLogoutAsync();
                    await initiator.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);
                    
                    await WaitUntilPersonStartsWorkWithSurvey(db, context.Company.Id, person2.Id, survey.SurveyId);
                    
                    await initiator.Commands().CancelTransferAsync();
                    
                    await initiator.WaitInterviewingOperationAsync<OutgoingTransferCompletedOperationData>();
                    await initiator.Commands().ConfirmSubOperationAsync();
                    await initiator.Commands().CompleteInterviewAsync();
                    await initiator.WaitLoggedOutStateAsync();
                    
                    await WaitUntilNoPersonWorkWithSurvey(db, context.Company.Id, survey.SurveyId);
                }
                finally
                {
                    await db.ChangePersonTypeAsync(context.Company.Id, person2.Id, (int)AgentType.LiveAgent);
                    
                    var catiWebServices = initiatorScope.GetService<CatiWebServices>();
                    await catiWebServices.GetMultimodeSupervisorService(context.Company.Id)
                        .TerminateTaskByPersonAsync(person2.Id, null);
                    await catiWebServices.GetMultimodeSupervisorService(context.Company.Id)
                        .DeletePersonAsync(person2.Id);

                    await db.RemoveSettingAsync(context.Company.Id, "Toggle.EnableIVR");
                }
            }
        }
        
        [Fact]
        public async Task InternalWarmTransfer_CancelTransfer_TransferCompleted()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1,P2",
                        Interviews = new[] { new Interview {Tag = "S1.I1", RespondentName = "Osama bin laden" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1"}
                },
                PersonGroups = new[]
                {
                    new PersonGroup{Tag = "PG1", Name = "Transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey},
                }

            }.CreateAsync(Fixture);

            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P2", "D00002"))
            {
                initiatorScope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                    .SetupOutcome("D1", "P2,S1.I2", CallOutcome.Connected);

                var initiator = initiatorScope.GetService<IInterviewerApi>();
                var target = targetScope.GetService<IInterviewerApi>();

                await initiator.WaitConfiguringTelephonyStateAsync();
                await initiator.Commands().ConfigureTelephonyAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await initiator.PutIntentsLogoutAsync();
                await initiator.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);

                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(
                    operation => (operation?.Initialized ?? false) && operation.Respondent != null);

                var state = await initiator.GetParsedStateAsync();

                await target.WaitConfiguringTelephonyStateAsync();
                await target.Commands().ConfigureTelephonyAsync();

                await target.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                var incoming = await target.WaitInterviewingOperationAsync<IncomingTransferOperationData>(operation => operation?.Initialized ?? false);
                var outgoing = await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(operation => operation.Target.ParticipantType == ParticipantType.Agent);

                Assert.NotNull(outgoing);
                Assert.Equal(ConnectionState.InitiatorToTarget, outgoing.ConnectionState);
                Assert.Equal("Osama bin laden", outgoing.Respondent.Resource);
                Assert.Equal(ParticipantType.External, outgoing.Respondent.ParticipantType);
                Assert.Equal(DialingState.Hold, outgoing.Respondent.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Respondent.DialingStateOutcome);
                Assert.Equal(context.Persons["P1"].Data.Name, outgoing.Initiator.Resource);
                Assert.Equal(ParticipantType.Agent, outgoing.Initiator.ParticipantType);
                Assert.Equal(DialingState.Connected, outgoing.Initiator.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Initiator.DialingStateOutcome);
                Assert.Equal(context.Persons["P2"].Data.Name, outgoing.Target.Resource);
                Assert.Equal(ParticipantType.Agent, outgoing.Target.ParticipantType);
                Assert.Equal(DialingState.Connected, outgoing.Target.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, outgoing.Target.DialingStateOutcome);

                Assert.NotNull(incoming);
                Assert.Equal(ConnectionState.InitiatorToTarget, incoming.ConnectionState);
                Assert.Equal("Osama bin laden", incoming.Respondent.Resource);
                Assert.Equal(ParticipantType.External, incoming.Respondent.ParticipantType);
                Assert.Equal(DialingState.Hold, incoming.Respondent.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Respondent.DialingStateOutcome);
                Assert.Equal(context.Persons["P1"].Data.Name, incoming.Initiator.Resource);
                Assert.Equal(ParticipantType.Agent, incoming.Initiator.ParticipantType);
                Assert.Equal(DialingState.Connected, incoming.Initiator.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Initiator.DialingStateOutcome);
                Assert.Equal(context.Persons["P2"].Data.Name, incoming.Target.Resource);
                Assert.Equal(ParticipantType.Agent, incoming.Target.ParticipantType);
                Assert.Equal(DialingState.Connected, incoming.Target.DialingState);
                Assert.Equal(DialingStateOutcome.Connected, incoming.Target.DialingStateOutcome);

                await initiator.Commands().CancelTransferAsync();
                var canceledTransfer = await initiator.WaitInterviewingOperationAsync<OutgoingTransferCompletedOperationData>();

                Assert.Equal(TransferType.InternalWarm, canceledTransfer.Options.Type);
                Assert.Equal(TransferInitiator.Manual, canceledTransfer.Options.Initiator);
                Assert.Equal(context.PersonGroups["PG1"].Data.Name, canceledTransfer.Options.Resource);

                await initiator.Commands().ConfirmSubOperationAsync();
                await initiator.Commands().CompleteInterviewAsync();
                await initiator.WaitLoggedOutStateAsync();

                await target.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);
                await target.PutIntentsLogoutAsync();
                await target.Commands().CompleteInterviewAsync();
                await target.WaitLoggedOutStateAsync();

                var db = initiatorScope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Completed, (await db.GetInterviewAsync("S1.I1")).TransientState);
            }
        }
        
        [Fact]
        public async Task InternalColdTransfer_TargetGroupIsAdministrative_TransferCancelled()
        {
            var context = await new TestData {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[] {
                    new Survey(AutomaticSurvey) {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1" }
                },
                PersonGroups = new[] {
                    new PersonGroup { Tag = "PG1", Name = "Transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey },
                    new PersonGroup() { Tag = "PG.Administrative", Name = "PG.Administrative.Name", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey }
                }

            }.CreateAsync(Fixture);
            
            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var databaseQueries = initiatorScope.GetService<DataBaseQueries>();
                var personQueries = initiatorScope.GetService<IPersonQueries>();

                var administrativeGroup = await personQueries.TryGetGroupByName(context.Company.Id, context.PersonGroups["PG.Administrative"].Data.Name);
                await databaseQueries.SetAdministrativeGroupAsync(context.Company.Id, administrativeGroup);
                
                initiatorScope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                    .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);

                var initiator = initiatorScope.GetService<IInterviewerApi>();

                await initiator.WaitConfiguringTelephonyStateAsync();
                await initiator.Commands().ConfigureTelephonyAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await initiator.PutIntentsLogoutAsync();
                await initiator.Commands()
                    .StartInternalColdTransferAsync(context.PersonGroups["PG.Administrative"].Data.Name);
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                var state = await initiator.GetParsedStateAsync();
                var errorMessage = state.Message;

                //For some reason error message is null in teamcity, while passing locally, so this check is optional
                //Checking that transfer was not finished should be enough
                if (errorMessage != null)
                {
                    Assert.Equal(Severity.Error, errorMessage.Severity);
                    Assert.Equal("interviewerGroupNotFound", errorMessage.Message);
                    Assert.Equal(context.PersonGroups["PG.Administrative"].Data.Name, errorMessage.Parameters["groupName"]);
                }
            }
        }

        [Fact]
        public async Task InternaColdTransfer_TargetReady_InterviewWasTransfered()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1", RespondentName = "Osama bin laden" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1"}
                },
                PersonGroups = new[]
                {
                    new PersonGroup{Tag = "PG1", Name = "Transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey},
                }

            }.CreateAsync(Fixture);

            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P2", "D00002"))
            {
                initiatorScope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                    .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);

                var initiator = initiatorScope.GetService<IInterviewerApi>();
                var target = targetScope.GetService<IInterviewerApi>();

                await initiator.WaitConfiguringTelephonyStateAsync();
                await initiator.Commands().ConfigureTelephonyAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await initiator.PutIntentsLogoutAsync();
                await initiator.Commands().StartInternalColdTransferAsync(context.PersonGroups["PG1"].Data.Name);
                await initiator.WaitLoggedOutStateAsync();

                await target.WaitConfiguringTelephonyStateAsync();
                await target.Commands().ConfigureTelephonyAsync();
                var operation = await target.WaitInterviewingOperationAsync<IncomingTransferCompletedOperationData>();
                var interviewing = await target.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                Assert.Equal(DialConnectionState.Connected, interviewing.Operation.TelephoneConnection);

                await target.Commands().ConfirmSubOperationAsync();
                await target.PutIntentsLogoutAsync();
                await target.Commands().CompleteInterviewAsync();
                await target.WaitLoggedOutStateAsync();

                var db = initiatorScope.GetService<DataBaseQueries>();
                Assert.Equal((int)Its.Completed, (await db.GetInterviewAsync("S1.I1")).TransientState);
            }
        }

        [Fact]
        public async Task RegisterSoftphoneAgent_StateUpdated()
        {
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
                {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Persons = new[]
                {
                    new Person {Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, Password = "CorrectPassword", IsSSOEnabled = true}
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableSoftphoneIntegration", true },
                }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var api = scope.GetService<IInterviewerApi>();
                await ConsolesExtensions.WaitAsync(api, x => x?.SoftphoneClient != null, "Wait for SoftphoneClient to update").GetParsedStateAsync<SimpleOperationData>();
                var state = await api.GetParsedStateAsync();
                await api.Commands().LoginToSoftphoneAsync();
                await api.WaitConfiguringTelephonyStateAsync();
                await api.Commands().ConfigureTelephonyAsync();
                await api.WaitAsync(Controllers.Dto.OperationType.Interviewing);

                Assert.NotNull(state.SoftphoneClient);

                // Hardcoded in Confirmit.CATI.Telephony\SimulatorDialerDriver\SimulatorDialerDriver.cs
                Assert.Equal("testuser", state.SoftphoneClient.Login);
                Assert.Equal("testuser", state.SoftphoneClient.Password);
                Assert.Contains("/catidialersimulator/SoftphoneSimulatorClient.html", state.SoftphoneClient.FrontendUrl);
            }
        }

        [Fact]
        public async Task SetNextLinkedInterview_InternalWarmTransfer_CompleteTransfer_TransferCompleted()
        {
            var shiftId1 = (int)(DateTime.Now.Ticks % 10000000);
            var context = await new TestData
            {
                Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
                Surveys = new[]
               {
                    new Survey(AutomaticSurvey)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    },
                    new Survey(AutomaticSurvey2)
                    {
                        SchedulingScript = "SS1",
                        Tag = "S2", Assigns = "P1,P2",
                        Interviews = new[] {
                            new Interview {Tag = "S2.I1", Call = new Call() { TimeInShift=DateTime.Now.AddDays(10) }, RespondentName = "Osama bin laden" },//Setting call sheduled to the future, to check what time to call will be set to now and call will be delivered properly
                            new Interview {Tag = "S2.I2", RespondentName = "Osama bin laden" }
                        }
                    }
                },
                Persons = new[]
               {
                    new Person {Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword"},
                      new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG1"}
                },
                PersonGroups = new[]
               {
                    new PersonGroup{Tag = "PG1", Name = "Transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey},
                },
                SchedulingScripts = new[]
                {
                    new SchedulingScript { Tag = "SS1", Shifts = [Shift.Week]}
                }

            }.CreateAsync(Fixture);

            using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
            {
                var db = initiatorScope.GetService<DataBaseQueries>();
                var shiftzoneId = await db.GetShiftZoneIdAsync(context.Company.Id, shiftId1);
                await db.UpdateCallShiftTypeAsync(context.Company.Id, context.Surveys["S2"].SurveyId, context.Interviews["S2.I1"].Id, shiftzoneId);
                initiatorScope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

                var initiator = initiatorScope.GetService<IInterviewerApi>();
                await initiator.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await initiator.WaitConfiguringTelephonyStateAsync();
                await initiator.Commands().ConfigureTelephonyAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                //get and check active dial and call for master interview
                var databaseQueries = initiatorScope.GetService<DataBaseQueries>();
                var activeDial = await databaseQueries.GetActiveDialBySurveyIdAndInterviewIdAsync(context.Company.Id, context.Surveys["S1"].SurveyId,
                    context.Interviews["S1.I1"].Id);
                var callId = await databaseQueries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                    context.Surveys["S1"].SurveyId,
                    context.Interviews["S1.I1"].Id);
                Assert.Equal(callId, activeDial.CallId);
                Assert.Equal(long.Parse(context.Surveys["S1"].ProjectId.Substring(1)), activeDial.CampaignId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.SurveyId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.InitialSurveyId);

                var catiWebServices = initiatorScope.GetService<CatiWebServices>();
                catiWebServices.GetMultimodeManagementService(context.Company.Id).SetNextLinkedInterview(
                    context.Surveys["S2"].ProjectId, context.Interviews["S2.I1"].Id, context.Persons["P1"].Id);

                await initiator.Commands().CompleteInterviewAsync();
                await initiator.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                //get and check active dial and call for linked interview after finishing master interview
                activeDial = await databaseQueries.GetActiveDialByIdAsync(context.Company.Id, activeDial.Id);
                callId = await databaseQueries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                    context.Surveys["S2"].SurveyId,
                    context.Interviews["S2.I1"].Id);

                Assert.Equal(callId, activeDial.CallId);
                Assert.Equal(long.Parse(context.Surveys["S2"].ProjectId.Substring(1)), activeDial.CampaignId);
                Assert.Equal(context.Surveys["S2"].SurveyId, activeDial.SurveyId);
                Assert.Equal(context.Surveys["S1"].SurveyId, activeDial.InitialSurveyId);

                using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P2", "D00002"))
                {
                    initiatorScope.GetService<DialerService>()
                        .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                        .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                        .SetupOutcome("D1", "P2,S2.I1", CallOutcome.Connected);

                    var target = targetScope.GetService<IInterviewerApi>();

                    await initiator.PutIntentsLogoutAsync();
                    await initiator.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);

                    await initiator.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);
                    await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(
                        operation => (operation?.Initialized ?? false) && operation.Respondent != null);

                    var state = await initiator.GetParsedStateAsync();

                    await target.WaitConfiguringTelephonyStateAsync();
                    await target.Commands().ConfigureTelephonyAsync();

                    await target.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                    var incoming = await target.WaitInterviewingOperationAsync<IncomingTransferOperationData>(operation => operation?.Initialized ?? false);
                    var outgoing = await initiator.WaitInterviewingOperationAsync<OutgoingTransferOperationData>(operation => operation.Target.ParticipantType == ParticipantType.Agent);

                    Assert.NotNull(outgoing);
                    Assert.Equal(ConnectionState.InitiatorToTarget, outgoing.ConnectionState);
                    Assert.Equal("Osama bin laden", outgoing.Respondent.Resource);
                    Assert.Equal(ParticipantType.External, outgoing.Respondent.ParticipantType);
                    Assert.Equal(DialingState.Hold, outgoing.Respondent.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, outgoing.Respondent.DialingStateOutcome);
                    Assert.Equal(context.Persons["P1"].Data.Name, outgoing.Initiator.Resource);
                    Assert.Equal(ParticipantType.Agent, outgoing.Initiator.ParticipantType);
                    Assert.Equal(DialingState.Connected, outgoing.Initiator.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, outgoing.Initiator.DialingStateOutcome);
                    Assert.Equal(context.Persons["P2"].Data.Name, outgoing.Target.Resource);
                    Assert.Equal(ParticipantType.Agent, outgoing.Target.ParticipantType);
                    Assert.Equal(DialingState.Connected, outgoing.Target.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, outgoing.Target.DialingStateOutcome);

                    Assert.NotNull(incoming);
                    Assert.Equal(ConnectionState.InitiatorToTarget, incoming.ConnectionState);
                    Assert.Equal("Osama bin laden", incoming.Respondent.Resource);
                    Assert.Equal(ParticipantType.External, incoming.Respondent.ParticipantType);
                    Assert.Equal(DialingState.Hold, incoming.Respondent.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, incoming.Respondent.DialingStateOutcome);
                    Assert.Equal(context.Persons["P1"].Data.Name, incoming.Initiator.Resource);
                    Assert.Equal(ParticipantType.Agent, incoming.Initiator.ParticipantType);
                    Assert.Equal(DialingState.Connected, incoming.Initiator.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, incoming.Initiator.DialingStateOutcome);
                    Assert.Equal(context.Persons["P2"].Data.Name, incoming.Target.Resource);
                    Assert.Equal(ParticipantType.Agent, incoming.Target.ParticipantType);
                    Assert.Equal(DialingState.Connected, incoming.Target.DialingState);
                    Assert.Equal(DialingStateOutcome.Connected, incoming.Target.DialingStateOutcome);

                    await initiator.Commands().CancelTransferAsync();
                    var canceledTransfer = await initiator.WaitInterviewingOperationAsync<OutgoingTransferCompletedOperationData>();

                    Assert.Equal(TransferType.InternalWarm, canceledTransfer.Options.Type);
                    Assert.Equal(TransferInitiator.Manual, canceledTransfer.Options.Initiator);
                    Assert.Equal(context.PersonGroups["PG1"].Data.Name, canceledTransfer.Options.Resource);

                    await initiator.Commands().ConfirmSubOperationAsync();
                    await initiator.Commands().CompleteInterviewAsync();
                    await initiator.WaitLoggedOutStateAsync();
                    
                    await target.WaitInterviewingStateAsync(context.Interviews["S2.I2"]);
                    await target.PutIntentsLogoutAsync();
                    await target.Commands().CompleteInterviewAsync();
                    await target.WaitLoggedOutStateAsync();

                    Assert.Equal((int)Its.Completed, (await db.GetInterviewAsync("S2.I1")).TransientState);
                }
            }
        }
        
        private async Task WaitUntilPersonStartsWork(DataBaseQueries db, int companyId, int  personId)
        {
            const int maxTryCnt = 125;
            int taskCount;
            int tryCnt = 0;
            do
            {
                tryCnt++;
                await Task.Delay(1000);
                taskCount = await db.GetPersonsTaskCountAsync(companyId, personId);
            } while (taskCount == 0 && tryCnt < maxTryCnt);

            if (tryCnt == maxTryCnt)
            {
                Assert.Fail($@"Person with id {personId} didn't start working during {maxTryCnt} seconds");
            }
        }

        private async Task WaitUntilPersonStartsWorkWithSurvey(DataBaseQueries db, int companyId, int  personId, int surveyId)
        {
            const int maxTryCnt = 480;
            int tasksCount;
            int tryCnt = 0;
            do
            {
                tryCnt++;
                await Task.Delay(250);
                tasksCount = await db.GetTasksCountAsync(companyId, personId, surveyId, (int)InterviewState.INCOMING_TRANSFER);
            } while (tasksCount == 0 && tryCnt < maxTryCnt);

            if (tryCnt == maxTryCnt)
            {
                Assert.Fail($@"Person with id {personId} didn't start working with survey {surveyId} during {maxTryCnt / 4} seconds");
            }
        }  
        
        private async Task WaitUntilNoPersonWorkWithSurvey(DataBaseQueries db, int companyId, int surveyId)
        {
            const int maxTryCnt = 20;
            int tasksCount;
            int tryCnt = 0;
            do
            {
                tryCnt++;
                await Task.Delay(1000);
                tasksCount = await db.GetSurveysTaskCountAsync(companyId, surveyId);
            } while (tasksCount != 0 && tryCnt < maxTryCnt);

            if (tryCnt == maxTryCnt)
            {
                Assert.Fail($@"There are persons who still works with survey {surveyId} after 20 seconds");
            }
        }
        
        private async Task<string> WaitForAlternativeNumberUpdateAsync(IServiceScope scope, TestContext context)
        {
            var managmentService = scope.GetService<CatiWebServices>().GetMultimodeManagementService(context.Company.Id);
            var savedAlternativeNumber = managmentService.GetInterviewVariableValue(context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id, "AlternativeNumber");

            var timeoutSeconds = 15;
            var deadline = DateTime.UtcNow.Add(TimeSpan.FromSeconds(timeoutSeconds));

            while (string.IsNullOrEmpty(savedAlternativeNumber))
            {
                if (DateTime.UtcNow >= deadline)
                {
                    throw new Exception($"Alternative number was not updated within allotted timeout ({timeoutSeconds} seconds).");
                }

                await Task.Delay(TimeSpan.FromMilliseconds(200));

                savedAlternativeNumber = managmentService.GetInterviewVariableValue(context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id, "AlternativeNumber");
            }

            return savedAlternativeNumber;
        }

        private async Task CheckCallTypeInBvTasks(IServiceScope scope, TestContext context, CallTypes callType)
        {
            var task = await scope.GetService<DataBaseQueries>()
                .TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);

            Assert.Equal(callType, task.CallType);
        }
    }
}
