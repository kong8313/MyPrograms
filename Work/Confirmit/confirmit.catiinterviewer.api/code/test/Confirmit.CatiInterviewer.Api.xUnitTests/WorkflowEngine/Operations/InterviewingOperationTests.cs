using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using MultimideManagmentService;
using AgentType = Confirmit.NetCore.Cati.Framework.Common.AgentType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class InterviewingOperationTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public InterviewingOperationTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task Start_AutomaticTaskChoice_InterviewAreStarted()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.Manual, DialType = DialType.Manual, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var person = context.Persons["P1"];

            await console.LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();
        }

        [Fact]
        public async Task PersonWithAutomaticTaskChoice_ProcessTwoInterviews_Ok()
        {
            var startTime = new DateTime(1, 1, 1);
            var respondentTimeDifference = new TimeSpan(0, 3, 0);
            var respondentTimezone = TimeZoneInfo.CreateCustomTimeZone("Eastern Standard Time",
                        new TimeSpan(-5, 0, 0),
                        " (GMT-05:00) Eastern Time (United States)",
                        "Eastern Standard Time");
            var defaultCallCenterTimezone = TimeZoneInfo.CreateCustomTimeZone("GTB Standard Time",
                        new TimeSpan(2, 0, 0),
                        " (GMT+02:00) Athens, Bucharest",
                        "GTB Standard Time"); ;
            var defaultCallCenterTimezoneId = 8;
            var timeZoneId = "1";

            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview() {Tag = "S1.I1", ITS = (int) Its.FreshSample, TimeZoneId = timeZoneId},
                            new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample, TimeZoneId = "0"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var timezoneService = serviceProvider.GetService<FrozenTimezoneService>();

            timezoneService.DifferenceFromUtc = respondentTimeDifference;
            timezoneService.DefaultCallCenterTimezoneId = defaultCallCenterTimezoneId;
            timezoneService.TimeZoneInfo = respondentTimezone;
            timezoneService.TimeZoneInfoForCallCenterTimezone = defaultCallCenterTimezone;

            serviceProvider.GetService<FrozenTimeService>().UtcNow = startTime;

            var console = await serviceProvider.GetConsole("P1").LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();

            Assert.Equal(1, console.LanguageService.GetSurveyLanguagesRequestsCount);

            var operation = state.Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(OperationType.Interviewing, operation.Type);
            Assert.Equal(context.Interviews["S1.I1"].Id, operation.InterviewId);
            Assert.Equal(context.Interviews["S1.I1"].Survey.ProjectId, operation.ProjectId);
            Assert.Equal(respondentTimeDifference.TotalMinutes, operation.TimezoneDifferenceInMinutes);
            Assert.Equal(respondentTimezone.DisplayName, operation.RespondentTimezoneName);
            Assert.Equal(startTime, operation.StartTime);

            console.Time.Shift(TimeSpan.FromMinutes(10));

            await console.CompleteInterviewAsync(13).WaitAsync();

            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, operation.ProjectId, operation.InterviewId);
            Assert.NotNull(history.ITS);
            Assert.Equal(13, history.ITS.Value);
            Assert.Equal(10 * 60, history.Duration);

            state = await console.GetStateAsync();
            operation = state.Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(OperationType.Interviewing, operation.Type);
            Assert.Equal(context.Interviews["S1.I2"].Id, operation.InterviewId);
            Assert.Equal(context.Interviews["S1.I2"].Survey.ProjectId, operation.ProjectId);
            Assert.Equal(defaultCallCenterTimezone.DisplayName, operation.RespondentTimezoneName);
        }

        [Fact]
        public async Task AutomaticTaskChoice_StartInterview_ConsoleDataCorrect()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview() {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        },
                        Languages = new[]
                        {
                            new Language { Id = 1, Name = "English", IsDefault = true },
                            new Language { Id = 2, Name = "Russian", IsDefault = false }
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var consoleData = await context.InitializeServices(_outputHelper).GetConsole("P1").LoginAsync().WaitAsync().GetStateAsync();

            var operation = consoleData.Operation as InterviewingOperationData;

            AssertLanguages(context.Surveys["S1"].Data.Languages, operation.SurveyLanguages);

            var interview = context.Interviews["S1.I1"];
            Assert.Equal(interview.Id, operation.InterviewId);
            Assert.Equal(interview.Survey.ProjectId, operation.ProjectId);
            Assert.Equal(Api.Controllers.Dto.OperationType.Interviewing, operation.Type);
            Assert.Equal(context.Surveys["S1"].Data.Name, operation.SurveyName);

            var person = context.Persons["P1"].Data;
            Assert.Equal(person.Name, actual: consoleData.Person.Name);
            Assert.Equal(person.DialType, consoleData.Person.DialType);
            Assert.Equal(person.TaskChoice, consoleData.Person.TaskChoice);
            Assert.Equal(context.Company.Id, consoleData.Person.CompanyId);

            Assert.Null(consoleData.Intents.BreakTypeId);
            Assert.False(consoleData.Intents.Logout);

            Assert.NotNull(consoleData.Commands.Single(x => x.Name == "CompleteInterview"));
        }

        [Fact]
        public async Task CompleteInterview_GetInterviewIn10minAndCompleteInterviewIn20min_InterviewIsCompletedWithCorrectTimings()
        {
            var context = new TestData() {
                Surveys = new[] {
                    new Survey() {
                        Tag = "S1",
                        Interviews = new[] { new Interview() { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");

            SchedulingScriptExecutionParameters complete = null;

            console.MemoryMultimodeManagementService.OnCompleteInterviewFunc =
                (companyId, interviewId, parameters) =>
                {
                    complete = parameters;
                    return true;
                };
            console.Tasks.BeforeTriggers.Add("InterviewLookup", (name) => { console.Time.Shift(TimeSpan.FromMinutes(10)); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            
            await console.InterviewQueries.IncrementCallAttemptCount(context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            
            var interviewingOperation = (await console.GetStateAsync()).Operation as InterviewingOperationData;
            console.Time.Shift(TimeSpan.FromMinutes(1));
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift(TimeSpan.FromMinutes(4));
            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I1");
            console.Time.Shift(TimeSpan.FromMinutes(10));
            await console.OpenendReviewAsync();
            console.Time.Shift(TimeSpan.FromMinutes(5));
            await console.CompleteInterviewAsync();

            Assert.Equal(OperationType.NoCalls, (await console.GetStateAsync()).Operation.Type);
            Assert.NotNull(complete);
            Assert.Equal(1, complete.CallAttemptNumber);
            Assert.Equal((int)TimeSpan.FromMinutes(10).TotalSeconds, complete.WaitingTime);
            Assert.Equal((int)TimeSpan.FromMinutes(1).TotalSeconds, complete.PreviewTime);
            Assert.Equal((int)TimeSpan.FromMinutes(20).TotalSeconds, complete.InterviewDurationTime);
            Assert.Equal((int)TimeSpan.FromMinutes(4).TotalSeconds, complete.ConnectedTime);
            Assert.Equal((int)TimeSpan.FromMinutes(10).TotalSeconds, complete.WrapTime);
            Assert.Equal((int)TimeSpan.FromMinutes(5).TotalSeconds, complete.OpenEndReviewDurationTime);
            
            Assert.NotNull(interviewingOperation);
            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, interviewingOperation.ProjectId, interviewingOperation.InterviewId);
            Assert.NotNull(history.ITS);
            Assert.Equal(13, history.ITS.Value);
            Assert.Equal(10 * 60, history.WaitingTime);
            Assert.Equal(20 * 60, history.Duration);
            Assert.Equal(1 * 60, history.PreviewTime);
            Assert.Equal(4 * 60, history.ConnectedTime);
            Assert.Equal(10 * 60, history.WrapTime);
            Assert.Equal(5 * 60, history.OpenEndReviewDuration);
        }

        private void AssertLanguages(Language[] expectedLanguages, IEnumerable<LanguageInfo> actualLanguages)
        {
            var languageInfos = actualLanguages as LanguageInfo[] ?? actualLanguages.ToArray();
            Assert.Equal(expectedLanguages.Count(), languageInfos.Count());

            foreach (var expectedLanguage in expectedLanguages)
            {
                var actualLanguage = languageInfos.FirstOrDefault(x => x.Id == expectedLanguage.Id);
                Assert.NotNull(actualLanguage);
                Assert.Equal(expectedLanguage.Name, actualLanguage.Name);
                Assert.Equal(expectedLanguage.IsDefault, actualLanguage.IsDefault);
            }
        }

        [Fact]
        public async Task ChangeInterviewLanguage_StartInterviewAndChangeLanguage_LanguageInStateCorrect()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview() {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        },
                        Languages = new[]
                        {
                            new Language { Id = 1, Name = "English", IsDefault = true },
                            new Language { Id = 2, Name = "Russian", IsDefault = false }
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            var interviewingOperation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(1, interviewingOperation.InterviewLanguage);

            consoleData = await console.SetInterviewLanguageAsync(2).WaitAsync().GetStateAsync();
            interviewingOperation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(2, interviewingOperation.InterviewLanguage);
        }

        [Fact]
        public async Task TwoInterviews_ChangePreferredLanguageDuringFirstInterview_LanguageForSecondInterviewCorrect()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample},
                        },
                        Languages = new[]
                        {
                            new Language { Id = 1, Name = "English", IsDefault = true },
                            new Language { Id = 2, Name = "Russian", IsDefault = false }
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            var interviewingOperation = consoleData.Operation as InterviewingOperationData;

            Assert.NotNull(interviewingOperation);
            Assert.Equal(1, interviewingOperation.InterviewLanguage);

            await console.SetInterviewLanguageAsync(2).WaitAsync();

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, interviewingOperation.ProjectId, interviewingOperation.InterviewId);
            Assert.NotNull(history.ITS);
            Assert.Equal(13, history.ITS.Value);

            interviewingOperation = consoleData.Operation as InterviewingOperationData;
            Assert.NotNull(interviewingOperation);
            Assert.Equal(2, interviewingOperation.InterviewLanguage);
            Assert.Contains("l=2", interviewingOperation.InterviewUrl);
        }

        [Fact]
        public async Task CompleteInterviewWithNotDefinedStatus_StatusTakenFromSurvey()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} },
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitInterviewAsync("S1.I1");
            
            var respondents = console.ServiceProvider.GetService<MemoryInterviewQueries>().Respondents;
            respondents["S1.I1"].Its = (int?)CallOutcome.Refusal;
            
            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Refusal, history.ITS.Value);
        }
        
        [Fact]
        public async Task CompleteInterviewWithNotDefinedStatus_ItsEmpty_StatusFromSurveyConvertedToIts()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"},
                            new Interview {Tag = "S1.I3"},
                            new Interview {Tag = "S1.I4"}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitInterviewAsync("S1.I1");
            
            var respondents = console.ServiceProvider.GetService<MemoryInterviewQueries>().Respondents;
            respondents["S1.I1"].Status = "complete";
            respondents["S1.I2"].Status = "screened";
            respondents["S1.I3"].Status = "quotafull";
            
            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Completed, history.ITS.Value);
            
            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Screened, history.ITS.Value);
            
            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I3"].Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.QuotaFail, history.ITS.Value);
            
            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I4"].Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Error, history.ITS.Value);
        }
        
        [Fact]
        public async Task CompleteInterviewWithNotDefinedStatus_StatusEmptyInSurvey_StatusSetToError()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitInterviewAsync("S1.I1");

            await consoleData.CompleteInterviewAsync((int)CallOutcome.NotDefined).WaitAsync();

            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Error, history.ITS.Value);
        }
        
        [Fact]
        public async Task TryToStartInterviewsWithTelephoneNumberInBlacklist()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TelephoneNumber = "123"},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample, TelephoneNumber = "456"}
                        },
                        IsTelephoneBlacklistSupported = true
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, Password = "CorrectPassword" }},
                BlacklistItems = new[]
                {
                    new BlacklistItem {Tag = "BLI1", TelephoneNumber = "123", Type = BlacklistPatternType.Equal},
                    new BlacklistItem {Tag = "BLI2", TelephoneNumber = "4", Type = BlacklistPatternType.StartWith},
                }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);

            var interviewQueries = services.GetService<MemoryInterviewQueries>();
            var callQueries = services.GetService<MemoryCallQueries>();

            Assert.Equal(CallOutcome.Blacklist,
                interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I1"].Id)
                    .TransientState);
            Assert.Equal(CallState.ToBeDeleted,
                callQueries.Calls.Single(x =>
                    x.Value.InterviewId == context.Interviews["S1.I1"].Id &&
                    x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);
            Assert.Equal(CallOutcome.Blacklist,
                interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I2"].Id)
                    .TransientState);
            Assert.Equal(CallState.ToBeDeleted,
                callQueries.Calls.Single(x =>
                    x.Value.InterviewId == context.Interviews["S1.I2"].Id &&
                    x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);
        }
        
        [Fact]
        public async Task StartIvr_InterviewIsStarted_InterviewIsFinishedWithCorrectItsFromVoiceXml()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryVoiceXmlService.Its = CallOutcome.Terminated;
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            Assert.Single(dialer.Login.History);
            Assert.Equal(context.Dialers["D1"].Id, dialer.Login.History[0].DialerId);
            Assert.Equal(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId), dialer.Login.History[0].CampaignId);
            Assert.Equal(context.Persons["P1"].Id.ToString(), dialer.Login.History[0].AgentId);
            Assert.Equal("User1", dialer.Login.History[0].AgentName);
            Assert.Equal(MultimideManagmentService.AgentType.IvrAgent, dialer.Login.History[0].AgentType);
            Assert.Equal("1", dialer.Login.History[0].AgentExtension);
            Assert.False(dialer.Login.History[0].IsPredictive);
            Assert.False(dialer.Login.History[0].IsLocal);
            Assert.Empty(dialer.GoReady.History);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            //Call outcome terminated is set in MemoryVoiceXmlService
            Assert.Equal((int)CallOutcome.Terminated, history.ITS.Value);
        }
        
        [Fact]
        public async Task StartIvr_InterviewIsFinishedWithCorrectStatusIfITSNotProvided()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryVoiceXmlService.Its = null;;
            MemoryVoiceXmlService.Status = "screened";
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            //Call outcome terminated is set in MemoryVoiceXmlService
            Assert.Equal((int)CallOutcome.Screened, history.ITS.Value);
        }
        [Fact]
        public async Task StartIvr_InterviewIsFinishedWithIncorrectStatusAndITs_ErrorStatus()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryVoiceXmlService.Its = null;;
            MemoryVoiceXmlService.Status = "wrong status";
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Error, history.ITS.Value);
        }
        
        [Fact]
        public async Task StartIvr_DialerSupportsCustomIvrPipeline_CustomIvrUsed()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryVoiceXmlService.Its = CallOutcome.Terminated;
            MemoryDialerService.IsCustomIvrPipelineSupported = true;
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            Assert.Single(dialer.Login.History);
            Assert.Equal(context.Dialers["D1"].Id, dialer.Login.History[0].DialerId);
            Assert.Equal(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId), dialer.Login.History[0].CampaignId);
            Assert.Equal(context.Persons["P1"].Id.ToString(), dialer.Login.History[0].AgentId);
            Assert.Equal("User1", dialer.Login.History[0].AgentName);
            Assert.Equal(MultimideManagmentService.AgentType.IvrAgent, dialer.Login.History[0].AgentType);
            Assert.Equal("1", dialer.Login.History[0].AgentExtension);
            Assert.False(dialer.Login.History[0].IsPredictive);
            Assert.False(dialer.Login.History[0].IsLocal);
            Assert.Empty(dialer.GoReady.History);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            Assert.Single(dialer.StartCustomIvrInterview.History);
            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>();
            var callForInterview = console.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            await services.GetService<DialerNotificationsController>().CustomIvrInterviewEnd(new CustomIvrInterviewEndNotificationData()
            {
                CompanyId = context.Company.Id,
                PersonId = context.Persons["P1"].Id,
                DialerId = context.Dialers["D1"].Id,
                CallId = callForInterview.Id,
                CallOutcome = CallOutcome.Connected,
                CampaignId = (long)long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                InterviewId = context.Interviews["S1.I1"].Id,
            });
            
            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.DroppedByRespondent, history.ITS.Value);
            // CallAttempt should be incremented in SE
            Assert.Equal(0, history.CallAttemptNumber);
            MemoryDialerService.IsCustomIvrPipelineSupported = false;
        }
        
        [Fact]
        public async Task StartIvr_DialerSupportsCustomIvrPipeline_CustomIvrUsed_OutcomeBusy_CallAttemptIncremented()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryVoiceXmlService.Its = CallOutcome.Busy;
            MemoryDialerService.IsCustomIvrPipelineSupported = true;
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            await console.ScheduleCallsAsync().WaitAsync();
            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            Assert.Single(dialer.StartCustomIvrInterview.History);
            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>();
            var callForInterview = console.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            await services.GetService<DialerNotificationsController>().CustomIvrInterviewEnd(new CustomIvrInterviewEndNotificationData()
            {
                CompanyId = context.Company.Id,
                PersonId = context.Persons["P1"].Id,
                DialerId = context.Dialers["D1"].Id,
                CallId = callForInterview.Id,
                CallOutcome = CallOutcome.Busy,
                CampaignId = (long)long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                InterviewId = context.Interviews["S1.I1"].Id,
            });
            
            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Busy, history.ITS.Value);
            // CallAttempt should be incremented in our code
            Assert.Equal(1, history.CallAttemptNumber);
            MemoryDialerService.IsCustomIvrPipelineSupported = false;
        }
        
        [Fact]
        public async Task StartIvr_DialerSupportsCustomIvrPipeline_InterviewConnected_ItsTakenFromSurveyDb()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryDialerService.IsCustomIvrPipelineSupported = true;
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            var respondents = console.ServiceProvider.GetService<MemoryInterviewQueries>().Respondents;
            respondents["S1.I1"].Its = (int?)CallOutcome.Refusal;
            respondents["S1.I1"].Status = "Refusal";
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            Assert.Single(dialer.Login.History);
            Assert.Equal(context.Dialers["D1"].Id, dialer.Login.History[0].DialerId);
            Assert.Equal(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId), dialer.Login.History[0].CampaignId);
            Assert.Equal(context.Persons["P1"].Id.ToString(), dialer.Login.History[0].AgentId);
            Assert.Equal("User1", dialer.Login.History[0].AgentName);
            Assert.Equal(MultimideManagmentService.AgentType.IvrAgent, dialer.Login.History[0].AgentType);
            Assert.Equal("1", dialer.Login.History[0].AgentExtension);
            Assert.False(dialer.Login.History[0].IsPredictive);
            Assert.False(dialer.Login.History[0].IsLocal);
            Assert.Empty(dialer.GoReady.History);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            Assert.Single(dialer.StartCustomIvrInterview.History);
            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>();
            var callForInterview = console.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            await services.GetService<DialerNotificationsController>().CustomIvrInterviewEnd(new CustomIvrInterviewEndNotificationData()
            {
                CompanyId = context.Company.Id,
                PersonId = context.Persons["P1"].Id,
                DialerId = context.Dialers["D1"].Id,
                CallId = callForInterview.Id,
                CallOutcome = CallOutcome.Connected,
                CampaignId = (long)long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                InterviewId = context.Interviews["S1.I1"].Id,
            });
            
            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.Refusal, history.ITS.Value);
            MemoryDialerService.IsCustomIvrPipelineSupported = false;
        }
        
        [Fact]
        public async Task StartIvr_DialerSupportsCustomIvrPipeline_InterviewConnected_ItsTakenFromSurveyDb_StatusEmpty_DroppedByRespondent()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsConnected = true, IsActive =  true } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AgentType = AgentType.IvrAgent} },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.EnableIVR", true },
                    { "Toggle.CatiAgent.IvrThread", true },
                }
            }.Create();
            MemoryDialerService.IsCustomIvrPipelineSupported = true;
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());
            var respondents = console.ServiceProvider.GetService<MemoryInterviewQueries>().Respondents;
            respondents["S1.I1"].Its = (int?)CallOutcome.Refusal;
            await console.ScheduleCallsAsync().WaitAsync();
            await console.CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.LoginToDialer, x.InternalType);
                });
            Assert.Single(dialer.Login.History);
            Assert.Equal(context.Dialers["D1"].Id, dialer.Login.History[0].DialerId);
            Assert.Equal(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId), dialer.Login.History[0].CampaignId);
            Assert.Equal(context.Persons["P1"].Id.ToString(), dialer.Login.History[0].AgentId);
            Assert.Equal("User1", dialer.Login.History[0].AgentName);
            Assert.Equal(MultimideManagmentService.AgentType.IvrAgent, dialer.Login.History[0].AgentType);
            Assert.Equal("1", dialer.Login.History[0].AgentExtension);
            Assert.False(dialer.Login.History[0].IsPredictive);
            Assert.False(dialer.Login.History[0].IsLocal);
            Assert.Empty(dialer.GoReady.History);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            Assert.Single(dialer.StartCustomIvrInterview.History);
            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>();
            var callForInterview = console.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            await services.GetService<DialerNotificationsController>().CustomIvrInterviewEnd(new CustomIvrInterviewEndNotificationData()
            {
                CompanyId = context.Company.Id,
                PersonId = context.Persons["P1"].Id,
                DialerId = context.Dialers["D1"].Id,
                CallId = callForInterview.Id,
                CallOutcome = CallOutcome.Connected,
                CampaignId = (long)long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                InterviewId = context.Interviews["S1.I1"].Id,
            });
            
            await console.WaitAsync().CheckOperationAsync<NoCallsOperationData>();
            var history = await console.InterviewHistoryQueries
                .GetLastAsync(context.Company.Id, context.Surveys.First().Value.ProjectId, context.Interviews.First().Value.Id);
            Assert.NotNull(history.ITS);
            Assert.Equal((int)CallOutcome.DroppedByRespondent, history.ITS.Value);
            MemoryDialerService.IsCustomIvrPipelineSupported = false;
        }
    }
}
