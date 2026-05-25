using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class ErrorTests
    {
        public ErrorTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task Login_LogoutWithException_Error()
        {
            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person() { Tag = "P1", Name = "User1", Password = "Pwd" }
                }
            }.Create();

            var console = context
                .InitializeServiceLocator(_outputHelper)
                .Decorate<IPersonService, CustomPersonServiceDecorator>()
                .BuildServiceProvider()
                .GetConsole("P1");
            await console.LoginAsync().WaitAsync();

            var state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            var operation = state.Operation as SimpleOperationData;
            Assert.NotNull(operation);
            Assert.Equal(OperationType.Waiting, state.Operation.Type);
            Assert.Equal(InternalOperationType.Logout, operation.InternalType);

            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.UnhandledError, state.Message.Message);
            Assert.NotNull(state.Message.Parameters);
            Assert.Equal(console.ServiceProvider.GetService<MemoryConfirmitScopeContext>().CorrelationId,
                state.Message.Parameters["correlationId"]);

            //check BackendErrorId = 300 in db task.ProblemId
            var dbTask = await console.GetDbTaskAsync();
            Assert.Equal(300, dbTask.ProblemId);
        }

        private class CustomPersonServiceDecorator : IPersonService
        {
            private readonly IPersonService _inner;

            public CustomPersonServiceDecorator(
                IPersonService inner)
            {
                _inner = inner;
            }

            public Task<PersonInfo> GetAsync(int companyId, int personId)
            {
                throw new Exception($"Unexpected exception in {nameof(GetAsync)}");
            }

            public Task ConfigureCallDelivery(int companyId, int personId)
            {
                return _inner.ConfigureCallDelivery(companyId, personId);
            }

            public Task ClearLoginGroupAsync(int companyId, int personId)
            {
                throw new Exception($"Unexpected exception in {nameof(ClearLoginGroupAsync)}");
            }

            public Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode taskChoicePermission)
            {
                throw new Exception($"Unexpected exception in {nameof(SetSelectedTaskChoiceMode)}");
            }

            public Task ClearImproperLogoutFlag(int companyId, int personId)
            {
                throw new Exception($"Unexpected exception in {nameof(ClearImproperLogoutFlag)}");
            }

            public Task<int[]> GetGroups(int companyId, int personId)
            {
                throw new Exception($"Unexpected exception in {nameof(GetGroups)}");
            }

            public Task<PersonGroupInfo> TryGetGroupByName(int companyId, string name)
            {
                throw new Exception($"Unexpected exception in {nameof(TryGetGroupByName)}");
            }

            public Task TerminateSession(int companyId, int personId)
            {
                throw new Exception($"Unexpected exception in {nameof(TerminateSession)}");
            }

            public Task<int> GetPersonsUnreadMessagesCount(int companyId, int personId, bool isTwoWayMessagingEnabled)
            {
                throw new NotImplementedException();
            }

            public Task SetPasswordUpdated(int companyId, int personId)
            {
                throw new NotImplementedException();
            }

            public Task SetDialType(int companyId, int personId, DialType dialType)
            {
                return Task.CompletedTask;
            }

            public Task SaveOriginalManualTaskChoice(int companyId, int personId)
            {
                return Task.CompletedTask;
            }

            public Task SynchronizeTaskChoices(int companyId, int personId)
            {                
                return Task.CompletedTask;
            }
        }
    }
}
