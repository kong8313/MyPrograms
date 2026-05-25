using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools
{
    public class TestConsole
    {
        private readonly PersonRef _person;
        public readonly ConsolesController Controller;

        public ServiceProvider ServiceProvider { get; }
        public TestContext Context { get; }

        public MemoryMultimodeManagementService MemoryMultimodeManagementService => ServiceProvider.GetService<MemoryMultimodeManagementService>();
        public MemoryInterviewQueries InterviewQueries => ServiceProvider.GetService<MemoryInterviewQueries>();
        public MemoryCallQueries CallQueries => ServiceProvider.GetService<MemoryCallQueries>();
        public FrozenTimeService Time => ServiceProvider.GetService<FrozenTimeService>();
        public SubscribableTaskExecutorDecorator Tasks => ServiceProvider.GetService<ITaskExecutor>() as SubscribableTaskExecutorDecorator;
        public MemoryTaskQueries TaskQueries => ServiceProvider.GetService<MemoryTaskQueries>();
        public MemoryInterviewHistoryQueries InterviewHistoryQueries =>
            ServiceProvider.GetService<MemoryInterviewHistoryQueries>();
        public MemoryTimeBreaksHistoryQueries TimeBreaksHistoryQueries =>
            ServiceProvider.GetService<MemoryTimeBreaksHistoryQueries>();
        public MemoryPersonSessionHistoryQueries PersonSessionHistoryQueries =>
            ServiceProvider.GetService<MemoryPersonSessionHistoryQueries>();
        public MemoryAuthoringService AuthoringService =>
            ServiceProvider.GetService<MemoryAuthoringService>();
        public MemoryLanguageService LanguageService =>
            ServiceProvider.GetService<MemoryLanguageService>();
        public MemoryRecordingQueries RecordingQueries =>
            ServiceProvider.GetService<MemoryRecordingQueries>();

        public TestConsole(ServiceProvider serviceProvider, string personTag)
        {
            ServiceProvider = serviceProvider;
            Controller = serviceProvider.GetAuthorizedService<ConsolesController>(personTag);
            Context = serviceProvider.GetService<TestContext>();
            _person = Context.Persons[personTag];
        }

        public async Task<TestConsole> CheckAsync(Action<ConsoleData> checker)
        {
            checker(await GetStateAsync());

            return this;
        }

        public async Task<TestConsole> CheckOperationAsync<TOperation>(Action<TOperation> checker = null)
        {
            var state = await GetStateAsync();

            var operation = state.Operation.Should().BeOfType<TOperation>().Subject;

            checker?.Invoke(operation);

            return this;
        }

        public async Task<TOperation> GetOperationAsync<TOperation>()
        {
            var state = await GetStateAsync();

            var operation = state.Operation.Should().BeOfType<TOperation>().Subject;

            return operation;
        }

        public async Task<DbTask> GetDbTaskAsync()
        {
            return await ServiceProvider
                .GetService<MemoryTaskQueries>()
                .TryGetByPersonIdAsync(0, _person.Id);
        }

        #region Async overloads

        public async Task<TestConsole> LoginAsync(string stationId = null)
        {
            await Controller.LoginAsync(new AuthData
            {
                CompanyAlias = Context.Company.Data.Alias,
                Login = _person.Data.Name,
                Password = _person.Data.Password,
                StationId = stationId
            });
            return this;
        }

        public async Task<TestConsole> LoginAsync(string password, string stationId = null)
        {
            await Controller.LoginAsync(new AuthData
            {
                CompanyAlias = Context.Company.Data.Alias,
                Login = _person.Data.Name,
                Password = password,
                StationId = stationId
            });
            return this;
        }

        public async Task<TestConsole> WaitAsync()
        {
            var executor = ServiceProvider.GetService<ITaskExecutor>() as SubscribableTaskExecutorDecorator;
            if (executor != null)
                await executor.Await();
            return this;
        }

        public async Task<TestConsole> WaitAsync<T>()
        {
            var executor = ServiceProvider.GetService<ITaskExecutor>() as SubscribableTaskExecutorDecorator;
            if (executor != null)
                await executor.Await();
            (await GetStateAsync()).Operation.Should().BeOfType<T>();
            return this;
        }

        public async Task<TestConsole> WaitSelectingSurveyAsync()
        {
            await WaitAsync();
            await CheckOperationAsync<SimpleOperationData>(x =>
            {
                x.Type.Should().Be(Api.Controllers.Dto.OperationType.SelectingSurvey);
            });
            return this;
        }

        public async Task<TestConsole> WaitInterviewAsync(string interviewTag = null)
        {
            await WaitAsync();
            await CheckOperationAsync<InterviewingOperationData>(x =>
            {
                if (interviewTag != null)
                {
                    var interview = Context.Interviews[interviewTag];
                    x.InterviewId.Should().Be(interview.Id);
                    x.ProjectId.Should().Be(interview.Survey.ProjectId);
                }
            });
            return this;
        }

        public async Task<TestConsole> WaitBreakAsync(string breakTag = null)
        {
            await WaitAsync();
            await CheckOperationAsync<BreakOperationData>(x =>
            {
                if (breakTag != null)
                {
                    var breakType = Context.BreakTypes[breakTag];
                    x.BreakType.Name.Should().Be(breakType.Data.Name);
                }
            });
            return this;
        }

        public async Task<TestConsole> WaitErrorAsync(string incident = null, string message = null, Action<ErrorOperationData> checker = null)
        {
            await WaitAsync();
            await CheckOperationAsync<ErrorOperationData>(x =>
            {
                if (incident != null)
                    x.Incident.Should().Be(incident);
                if (message != null)
                    x.Message.Message.Should().Be(message);
                checker?.Invoke(x);
            });
            return this;
        }

        public async Task<ConsoleState> GetInternalStateAsync()
        {
            return await ServiceProvider.GetService<DispatcherFactory>().Create(Context.Company.Id, _person.Id)
                .GetAsync();
        }

        public async Task<ConsoleData> GetStateAsync()
        {
            var actionResult = await Controller.GetState();
            return (actionResult.Result as ObjectResult)?.Value as ConsoleData;
        }

        public async Task<TestConsole> SaveEventsAsync(EventsBatchData batch)
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            var body = JsonSerializer.Serialize(batch, options);
            Controller.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
            var result = await Controller.SaveEvents() as IStatusCodeActionResult;
            Assert.Equal((int)HttpStatusCode.NoContent, result?.StatusCode);
            return this;
        }

        internal async Task<TestConsole> ExecuteCommandAsync<T>(string name, T data, int expectedStatusCodeResult = (int)HttpStatusCode.OK) where T : IEvent
        {
            var state = await GetStateAsync();
            var command = state.Commands.Single(x => x.Name == name);
            return await ExecuteCommandAsync(command, data, expectedStatusCodeResult);
        }

        public async Task<TestConsole> ExecuteCommandAsync<T>(CommandData command, T data, int expectedStatusCodeResult = (int)HttpStatusCode.OK) where T : IEvent
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var body = JsonSerializer.Serialize(data, options);
            Controller.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
            var result = await Controller.ExecuteCommandAsync(command.Name, command.ETag) as IStatusCodeActionResult;
            Assert.Equal(expectedStatusCodeResult, result?.StatusCode);
            return this;
        }

        internal async Task<TestConsole> ExecuteAndCheckCommandAsync<T>(string name, T data,
            int expectedStatusCodeResult = (int)HttpStatusCode.OK) where T : IEvent
        {
            var console = await ExecuteCommandAsync(name, data, expectedStatusCodeResult);
            return await console.CheckAsync(state => state.Message?.Message.Should().NotBe(MessageCode.UnhandledError));
        }

        public async Task<TestConsole> SetPendingLogoutAsync()
        {
            await Controller.SetPendingLogoutAsync();
            return this;
        }

        public async Task<TestConsole> DeletePendingLogoutAsync()
        {
            await Controller.DeletePendingLogoutAsync();
            return this;
        }

        public async Task<TestConsole> ScheduleCallsAsync()
        {
            await ServiceProvider.GetService<NotificationsController>().ScheduleAsync(new NotificationData
            {
                CompanyId = Context.Company.Id
            });
            return this;
        }

        public async Task<TestConsole> NotifyAutomaticSurveyChangedAsync(int personId, int newSurveyId)
        {
            await ServiceProvider.GetService<NotificationsController>().ChangeAutomaticSurveyAsync(new ChangeAutomaticSurveyNotificationData()
            {
                CompanyId = Context.Company.Id,
                PersonId = personId,
                NewSurveyId = newSurveyId
            });
            return this;
        }

        public async Task<TestConsole> NotifySupervisorMessageAsync(int[] personIds, string supervisorName, string message)
        {
            await ServiceProvider.GetService<NotificationsController>().SendNewMessage(new NewOneWayMessageNotificationData()
            {
                CompanyId = Context.Company.Id,
                Ids = personIds,
                SupervisorName = supervisorName,
                Message = message,
            });
            return this;
        }

        public async Task<TestConsole> UpdateConnectionStatusAsync(int personId, string connectionId, bool connected)
        {
            var result = await ServiceProvider.GetService<NotificationsConsoleController>().UpdateConnectionStatusAsync(
                new UpdateConnectionStateNotificationData
                {
                    CompanyId = Context.Company.Id,
                    PersonId = personId,
                    ConnectionId = connectionId,
                    Connected = connected
                });
            Assert.IsType<OkResult>(result);
            await WaitAsync();
            return this;
        }

        public async Task<TestConsole> UpdateSelectTaskChoiceIntentAsync(bool changeTaskChoice)
        {
            return await ExecuteCommandAsync("UpdateTaskChoiceIntent", new UpdateTaskChoiceIntentEvent { UpdateTaskChoiceIntent = changeTaskChoice });
        }

        public async Task<TestConsole> SelectTaskChoiceAsync(TaskChoiceMode taskChoice = TaskChoiceMode.Automatic, int expectedStatusCodeResult = (int)HttpStatusCode.OK)
        {
            return await ExecuteCommandAsync("SelectTaskChoice", new SelectTaskChoiceEvent { TaskChoice = taskChoice }, expectedStatusCodeResult);
        }

        public async Task<TestConsole> SelectDialTypeAsync(DialType dialType, int expectedStatusCodeResult = (int)HttpStatusCode.OK)
        {
            return await ExecuteCommandAsync("SelectDialType", new SelectDialTypeEvent() { DialType = dialType }, expectedStatusCodeResult);
        }

        public async Task<TestConsole> ReturnFromTaskChoiceAsync(int expectedStatusCodeResult = (int)HttpStatusCode.OK)
        {
            return await ExecuteCommandAsync("ReturnFromTaskChoice", new ReturnFromTaskChoiceEvent(), expectedStatusCodeResult);
        }

        public async Task<TestConsole> CompleteInterviewAsync(int its = 13)
        {
            return await ExecuteCommandAsync("CompleteInterview", new CompleteInterviewEvent { Its = its });
        }

        public async Task<TestConsole> CommitInterviewStartAsync()
        {
            return await ExecuteCommandAsync("CommitInterviewStart", new CommitInterviewStartEvent());
        }

        public async Task<TestConsole> OpenendReviewAsync()
        {
            return await ExecuteCommandAsync("OpenendReview", new OpenendReviewEvent());
        }

        public async Task<TestConsole> StartTransferAsync(TransferType type, string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            return await ExecuteCommandAsync("TransferStart", new TransferStartEvent { Type = type, Initiator = initiator, Resource = resource });
        }

        public async Task<TestConsole> StartInternalColdTransferAsync(string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            return await StartTransferAsync(TransferType.InternalCold, resource, initiator);
        }

        public async Task<TestConsole> StartInternalWarmTransferAsync(string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            return await StartTransferAsync(TransferType.InternalWarm, resource, initiator);
        }

        public async Task<TestConsole> StartExternalColdTransferAsync(string externalNumber, TransferInitiator initiator = TransferInitiator.Manual)
        {
            return await StartTransferAsync(TransferType.ExternalCold, externalNumber, initiator);
        }

        public async Task<TestConsole> StartExternalWarmTransferAsync(string externalNumber, TransferInitiator initiator = TransferInitiator.Manual)
        {
            return await StartTransferAsync(TransferType.ExternalWarm, externalNumber, initiator);
        }

        public async Task<TestConsole> CancelTransferAsync()
        {
            return await ExecuteCommandAsync("TransferCancel", new TransferCancelEvent());
        }

        public async Task<TestConsole> CompleteTransferAsync()
        {
            return await ExecuteCommandAsync("TransferComplete", new TransferCompleteEvent());
        }

        public async Task<TestConsole> ConfigureTransferAsync(ConnectionState connectionState)
        {
            return await ExecuteCommandAsync("TransferConfigure", new TransferConfigureEvent() { ConnectionState = connectionState });
        }

        public async Task<TestConsole> UpdateBreakIntentAsync(int? breakTypeId)
        {
            return await ExecuteCommandAsync("UpdateBreakIntent", new UpdateBreakIntentEvent { BreakTypeId = breakTypeId });
        }

        public async Task<TestConsole> UpdateBreakIntentAsync(string breakTypeTag)
        {
            var breakTypeId = string.IsNullOrEmpty(breakTypeTag) ? (int?)null : Context.BreakTypes[breakTypeTag].Id;
            return await ExecuteCommandAsync("UpdateBreakIntent", new UpdateBreakIntentEvent() { BreakTypeId = breakTypeId });
        }

        public async Task<TestConsole> StartRecordingAsync()
        {
            return await ExecuteCommandAsync("StartRecording", new RecordingController.StartEvent());
        }

        public async Task<TestConsole> SetInterviewLanguageAsync(int languageId)
        {
            return await ExecuteCommandAsync("SetInterviewLanguage", new SetInterviewLanguageEvent { InterviewLanguageId = languageId });
        }

        public async Task<TestConsole> SelectSurveyAsync(string projectId)
        {
            return await ExecuteCommandAsync("SelectSurvey", new SelectSurveyEvent { ProjectId = projectId });
        }

        public async Task<TestConsole> SelectInterviewAsync(string projectId, int interviewId)
        {
            return await ExecuteCommandAsync("SelectInterview", new SelectInterviewEvent { ProjectId = projectId, InterviewId = interviewId });
        }

        public async Task<TestConsole> SelectInterviewAsync(string interviewTag)
        {
            var interview = Context.Interviews[interviewTag];
            return await ExecuteCommandAsync("SelectInterview", new SelectInterviewEvent { ProjectId = interview.Survey.ProjectId, InterviewId = interview.Id });
        }

        public async Task<TestConsole> ConfirmAsync(ConfirmOption option)
        {
            return await ExecuteCommandAsync("Confirm", new ConfirmEvent { Option = option });
        }

        public async Task<TestConsole> CreateInterviewAsync(string projectId)
        {
            return await ExecuteCommandAsync("CreateInterview", new CreateInterviewEvent { ProjectId = projectId });
        }

        public async Task<TestConsole> ClearMessageStateAsync()
        {
            return await ExecuteCommandAsync("ClearMessageState", new CreateInterviewEvent());
        }

        public async Task<TestConsole> DisableTelephonyAsync()
        {
            return await ExecuteCommandAsync("ConfigureTelephony", new ConfigureTelephonyEvent { Disable = true });
        }

        public async Task<TestConsole> SoftphoneClientLoginResultCommandAsync(bool isSuccess)
        {
            if (isSuccess)
                return await ExecuteCommandAsync("SoftphoneClientLoginSucceed", new SoftphoneClientLoginSucceedEvent());
            else
                return await ExecuteCommandAsync("SoftphoneClientLoginFailed", new SoftphoneClientLoginFailedEvent());
        }

        public async Task<TestConsole> EnableTelephonyAsync(string extensionNumber = "123")
        {
            return await ExecuteCommandAsync("ConfigureTelephony", new ConfigureTelephonyEvent { Disable = false, ExtensionNumber = extensionNumber });
        }

        public async Task<TestConsole> DialAsync(string phoneNumber, string dialingText = "custom dialing message", int expectedStatusCodeResult = (int)HttpStatusCode.OK)
        {
            return await ExecuteAndCheckCommandAsync("Dial", new DialEvent { PhoneNumber = phoneNumber, DialingText = dialingText }, expectedStatusCodeResult);
        }

        public async Task<TestConsole> RedialAsync(string phoneNumber, int expectedStatusCodeResult = (int)HttpStatusCode.OK)
        {
            return await ExecuteAndCheckCommandAsync("Redial", new DialEvent { PhoneNumber = phoneNumber }, expectedStatusCodeResult);
        }

        public async Task<TestConsole> HangupAsync()
        {
            return await ExecuteAndCheckCommandAsync("Hangup", new HangupEvent());
        }

        public async Task<TestConsole> ConfirmSubOperationAsync()
        {
            return await ExecuteAndCheckCommandAsync("ConfirmSubOperation", new HangupEvent());
        }

        public async Task<TestConsole> StartPlaybackAsync(string soundFileName, bool isTriggeredAutomatically)
        {
            return await ExecuteAndCheckCommandAsync("StartPlayback", new StartPlaybackEvent() { SoundFileName = soundFileName, StartPlaybackAutomatically = isTriggeredAutomatically });
        }

        public async Task<TestConsole> StopPlaybackAsync()
        {
            return await ExecuteAndCheckCommandAsync("StopPlayback", new StopPlaybackEvent());
        }

        public async Task<TestConsole> PauseOrResumePlaybackAsync()
        {
            return await ExecuteAndCheckCommandAsync("PauseOrResumePlayback", new PauseOrResumePlaybackEvent());
        }

        public async Task<TestConsole> ClearSupervisorMessageAsync()
        {
            return await ExecuteCommandAsync("ClearSupervisorMessage", new ClearSupervisorMessageEvent { });
        }

        #endregion

        public class DebugData
        {
            public ConsoleData State { get; }
            public ConsoleState Internal { get; }
            public OperationData Operation => State.Operation;
            public ConsoleOperationState[] OperationStack
            {
                get
                {
                    var result = new List<ConsoleOperationState>();
                    var operation = Internal.Workflow;

                    while (operation is ConsoleWorkflowState workflow)
                    {
                        result.Add(workflow);
                        operation = workflow.Operation;
                    }

                    result.Add(operation);

                    result.Reverse();

                    return result.ToArray();
                }
            }

            public DebugData(ConsoleData state, ConsoleState internalState)
            {
                State = state;
                Internal = internalState;
            }
        }

        public async Task<DebugData> DebugAsync()
        {
            var state = await GetStateAsync();
            var internalState = await GetInternalStateAsync();
            return new DebugData(state, internalState);
        }
    }
}
