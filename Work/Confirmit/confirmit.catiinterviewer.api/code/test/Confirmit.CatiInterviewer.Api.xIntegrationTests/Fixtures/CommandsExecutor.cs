using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    public class CommandsExecutor
    {
        private readonly IInterviewerApi _interviewerApi;

        public CommandsExecutor(IInterviewerApi interviewerApi)
        {
            _interviewerApi = interviewerApi;
        }

        private async Task ExecuteCommandAsync(string commandName, object body = null)
        {
            ConsoleData state = null;
            try
            {
                Assert.False(string.IsNullOrWhiteSpace(commandName));

                var api = await _interviewerApi.WaitAsync();
                state = await api.GetParsedStateAsync();

                var command = state.Commands.Single(x => x.Name == commandName);

                await _interviewerApi.ExecuteCommandAsync(command, body ?? new { });
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to execute command '{commandName}' current state: {state}", ex);
            }
        }

        public async Task SelectTaskChoiceAsync(TaskChoiceMode taskChoice) => await ExecuteCommandAsync("SelectTaskChoice", new { taskChoice = taskChoice });
        public async Task SelectDialTypeAsync(DialType dialType) => await ExecuteCommandAsync("SelectDialType", new { dialType = dialType });
        
        public async Task CommitInterviewStartAsync() => await ExecuteCommandAsync("CommitInterviewStart");

        public async Task CompleteInterviewAsync(Its its = Its.Completed) => await ExecuteCommandAsync("CompleteInterview", new { its = (int)its });

        public async Task UpdateBreakIntentAsync(int? breakTypeId) => await ExecuteCommandAsync("UpdateBreakIntent", new { breakTypeId = breakTypeId });

        public async Task UpdateTaskChoiceIntentAsync(bool value) => await ExecuteCommandAsync("UpdateTaskChoiceIntent", new { updateTaskChoiceIntent = value });

        public async Task SelectSurveyAsync(string projectId) => await ExecuteCommandAsync("SelectSurvey", new { projectId = projectId });

        public async Task SelectInterviewAsync(string projectId, int interviewId) => await ExecuteCommandAsync("SelectInterview", new { projectId = projectId, interviewId = interviewId });

        public async Task CreateInterviewAsync(string projectId) => await ExecuteCommandAsync("CreateInterview", new { projectId = projectId });

        public async Task ConfigureTelephonyAsync(bool disable = false, string extensionNumber = null) => await ExecuteCommandAsync("ConfigureTelephony", new { disable = disable, extensionNumber = extensionNumber });

        public async Task StartInternalWarmTransferAsync(string groupName) => await ExecuteCommandAsync("TransferStart", new { resource = groupName, type = "internalWarm", initiator = "manual" });

        public async Task StartInternalColdTransferAsync(string groupName) => await ExecuteCommandAsync("TransferStart", new { resource = groupName, type = "internalCold", initiator = "manual" });

        public async Task CompleteTransferAsync() => await ExecuteCommandAsync("TransferComplete");

        public async Task CancelTransferAsync() => await ExecuteCommandAsync("TransferCancel");

        public async Task DialAsync(string phoneNumber = "", string dialingText = null) => await ExecuteCommandAsync("Dial", new { phoneNumber = phoneNumber, DialingText = dialingText });

        public async Task RedialAsync(string phoneNumber = "") => await ExecuteCommandAsync("Redial", new { phoneNumber });

        public async Task ConfirmSubOperationAsync() => await ExecuteCommandAsync("ConfirmSubOperation");

        public async Task LoginToSoftphoneAsync() => await ExecuteCommandAsync("SoftphoneClientLoginSucceed");
        
        public async Task OpenendReviewAsync() => await ExecuteCommandAsync("OpenendReview");
    }
}