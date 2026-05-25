using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class LoginSoftphoneAgentOperationController : BaseOperationController<LoginSoftphoneAgentOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public DialerConfiguration Configuration { get; set; }
        }

        public class StartEvent : IEvent
        {
            public DialerConfiguration Configuration { get; }

            public StartEvent(DialerConfiguration configuration)
            {
                Configuration = configuration;
            }
        }

        public class FailedEvent : IEvent
        {
            public DialerConfiguration Configuration { get; }

            public FailedEvent(DialerConfiguration configuration)
            {
                Configuration = configuration;
            }
        }

        public class CompletedEvent : IEvent
        {
            public DialerConfiguration Configuration { get; }

            public CompletedEvent(DialerConfiguration configuration)
            {
                Configuration = configuration;
            }
        }

        public LoginSoftphoneAgentOperationController() : base(OperationType.LoginToSoftphone)
        {
        }

        public static OperationStarter<State> Create(DialerConfiguration configuration)
        {
            return new OperationStarter<State>(new StartEvent(configuration));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Configuration = e.Configuration;
                    scheduler.Schedule("RegisterSoftphoneAgent", RegisterSoftphoneAgent, state.Person, e.Configuration.DialerId);
                    break;
                case SoftphoneClientRegisteredEvent e:
                    if (state.SoftphoneClient?.FrontendUrl == e.FrontendUrl)
                    {
                        // If frontend url is the same, no need to relogin softphone client
                        scheduler.Schedule(new CompletedEvent(operation.Configuration));
                    }
                    state.SoftphoneClient = new SoftphoneClient
                    {
                        Login = e.Login,
                        Password = e.Password,
                        FrontendUrl = e.FrontendUrl,
                        Host = e.Host
                    };
                    break;
                case SoftphoneClientLoginSucceedEvent _:
                    scheduler.Schedule(new CompletedEvent(operation.Configuration));
                    break;
                case SoftphoneClientLoginFailedEvent _:
                    scheduler.Schedule(new FailedEvent(operation.Configuration));
                    break;
            }
        }

        private async Task RegisterSoftphoneAgent(IDispatcher dispatcher, PersonInfo person, int dialerId)
        {
            var isSoftphoneIntegrationSupported = await dispatcher.DialerService.DoesDialerSupportSoftphoneIntegration(person.CompanyId, dialerId);
            if (isSoftphoneIntegrationSupported)
            {
                try
                {
                    var softphoneClientCredentials = await dispatcher.TelephonyService.RegisterAgentSoftphone(person.CompanyId, dialerId, person.Id, person.Name);
                    await dispatcher.RaiseEventAsync(new SoftphoneClientRegisteredEvent(softphoneClientCredentials.Login, softphoneClientCredentials.Password, softphoneClientCredentials.Host, softphoneClientCredentials.FrontendUrl, softphoneClientCredentials.Extension));
                    return;
                }
                catch (Exception ex)
                {
                    dispatcher.Logger.LogError(ex, "Error during registering softphone agent.");
                }
            }
            await dispatcher.RaiseEventAsync(new SoftphoneClientLoginFailedEvent());
        }
    }
}
