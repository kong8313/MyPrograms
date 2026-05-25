using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class LogoutFromDialerOperationController : BaseOperationController<LogoutFromDialerOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
        }

        public class StartEvent : IEvent { }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public DialerErrorCode TelephonyError { get; set; }

            public FailedEvent(DialerErrorCode telephonyError)
            {
                TelephonyError = telephonyError;
            }
        }

        public class CompletedEvent : IEvent { }

        public LogoutFromDialerOperationController() : base(WorkflowEngine.Common.OperationType.LogoutFromDialer)
        {
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    scheduler.Schedule("LogoutFromDialer", LogoutFromDialer, state.Telephony, state.Person);
                    break;
                case AgentStateEvent e:
                    switch (e.AgentState)
                    {
                        case AgentState.LOGGEDOUT:
                            state.Telephony.Dialer = null;
                            state.Telephony.IsPredictive = false;
                            state.Telephony.ActiveDial = null;
                            state.Telephony.CallId = null;
                            state.Telephony.CampaignId = null;
                            state.Telephony.IsAgentAvailableForInterviewing = false;
                            state.Telephony.LastDialerCallOutcomeEvent = null;
                            state.Telephony.LastDialerScreenPopEvent = null;
                            scheduler.Schedule(new CompletedEvent());
                            break;
                    }
                    break;
            }
        }

        private async Task LogoutFromDialer(IDispatcher dispatcher, ConsoleTelephonyState configuration, PersonInfo person)
        {
            try
            {
                await dispatcher.RecordingService.StopAudioMonitoring(person.CompanyId, person.Id);

                if (configuration.Dialer != null)
                {
                    await dispatcher.TelephonyService.Logout(
                            person.CompanyId,
                            configuration.Dialer.DialerId,
                            (long)configuration.CampaignId,
                            configuration.IsPredictive,
                            person.Id);
                }
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }
        }
    }
}
