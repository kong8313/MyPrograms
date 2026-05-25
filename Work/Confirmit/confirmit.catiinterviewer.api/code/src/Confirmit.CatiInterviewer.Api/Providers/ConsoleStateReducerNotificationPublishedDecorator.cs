using System;
using System.Threading.Tasks;
using Azure.Core;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.Api.Providers
{
    public class ConsoleStateReducerNotificationPublishedDecorator : IConsoleStateReducer
    {
        private readonly IConsoleStateReducer _inner;
        private readonly IMessageBrokerService _messageBrokerService;
        private readonly ConsoleStateService _consoleStateService;
        private readonly IToggleSettingsProvider _toggleSettingsProvider;

        public ConsoleStateReducerNotificationPublishedDecorator(
            IConsoleStateReducer inner,
            IMessageBrokerService messageBrokerService,
            ConsoleStateService consoleStateService,
            IToggleSettingsProvider toggleSettingsProvider)
        {
            _inner = inner;
            _messageBrokerService = messageBrokerService;
            _consoleStateService = consoleStateService;
            _toggleSettingsProvider = toggleSettingsProvider;
        }

        public async Task<ConsoleState> GetAsync(int companyId, int personId)
        {
            return await _inner.GetAsync(companyId, personId);
        }

        public async Task<ConsoleState> ReduceAsync(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer)
        {
            ConsoleState state;
            using (new ExecutionTimeLogger("ReduceWithDbUpdate"))
            {
               state = await _inner.ReduceAsync(companyId, personId, reducer);
            }

            var consoleData = _toggleSettingsProvider.SendConsoleStateInRmqPayload(companyId)
                ? _consoleStateService.ConvertToDto(state)
                : null;

            _messageBrokerService.SendConsoleStateChangedNotification(companyId, personId, state?.ConnectionState?.MessageBrokerRoutingKey, consoleData);
            return state;
        }
    }
}
