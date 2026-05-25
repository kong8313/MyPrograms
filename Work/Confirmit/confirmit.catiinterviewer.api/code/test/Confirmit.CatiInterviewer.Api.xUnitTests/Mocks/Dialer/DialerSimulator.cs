using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using Microsoft.Extensions.DependencyInjection;
using MultimideManagmentService;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;
using TargetType = MultimideManagmentService.TargetType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer
{
    public class DialerSimulator
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IPersonQueries _personQueries;
        private readonly MemoryActiveDialQueries _activeDialQueries;
        public TestContext Context { get; }

        public DialerMethod<LoginArgs, int> Login { get; private set; }
        public DialerMethod<LogoutArgs, int> Logout { get; private set; }
        public DialerMethod<KillAgentArgs, int> KillAgent { get; private set; }
        public DialerMethod<SetCampaignArgs, int> SetCampaign { get; private set; }
        public DialerMethod<SetGroupsArgs, int> SetGroups { get; private set; }
        public DialerMethod<GoReadyArgs, int> GoReady { get; private set; }
        public DialerMethod<GoNotReadyArgs, int> GoNotReady { get; private set; }
        public DialerMethod<IsPersonModeSupportedArgs, bool> IsPersonModeSupported { get; private set; }
        public DialerMethod<CompleteCallArgs, int> CompleteCall { get; private set; }
        public DialerMethod<SendNumberToAgentArgs, int> SendNumberToAgent { get; private set; }
        public DialerMethod<CompletePreviewArgs, int> CompletePreview { get; private set; }
        public DialerMethod<ConnectInboundCallToAgentArgs, int> ConnectInboundCallToAgent { get; private set; }
        public DialerMethod<DropInboundCallArgs, int> DropInboundCall { get; private set; }
        public DialerMethod<RedialArgs, int> Redial { get; private set; }
        public DialerMethod<HangupArgs, int> Hangup { get; private set; }
        public DialerMethod<SetNextInterviewArgs, int> SetNextInterview { get; private set; }
        public DialerMethod<StartPlaybackArgs, Telephony_StartPlaybackResponse> StartPlayback { get; private set; }
        public DialerMethod<int, int> StopPlayback { get; private set; }
        public DialerMethod<int, int> PauseOrResumePlayback { get; private set; }
        public DialerMethod<TransferStartArgs, int> TransferStart { get; private set; }
        public DialerMethod<TransferSetTargetArgs, int> TransferSetTarget { get; private set; }
        public DialerMethod<TransferSetConnectionStateArgs, int> TransferSetConnectionState { get; private set; }
        public DialerMethod<TransferCompleteArgs, int> TransferComplete { get; private set; }
        public DialerMethod<TransferCancelArgs, int> TransferCancel { get; private set; }
        public DialerMethod<RegisterAgentSoftphoneArgs, Telephony_RegisterAgentSoftphoneResponse> RegisterAgentSoftphone { get; private set; }
        public DialerMethod<StartCustomIvrInterviewArgs, int> StartCustomIvrInterview { get; private set; }


        public DialerNotificationsController Notificator => _serviceProvider.GetService<DialerNotificationsController>();

        public string FixedNotificationId { get; private set; }

        public DialerSimulator(TestContext context, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _personQueries = _serviceProvider.GetService<IPersonQueries>();
            _activeDialQueries = _serviceProvider.GetService<MemoryActiveDialQueries>();
            Context = context;

            InitDefault();
        }

        private void InitDefault()
        {
            Login = new DialerMethod<LoginArgs, int>(this, async (s, a) => await s.SendAgentStateAsync(a, AgentState.LOGGEDIN));

            Logout = new DialerMethod<LogoutArgs, int>(this, async (s, a) => await s.SendAgentStateAsync(a, AgentState.LOGGEDOUT));

            KillAgent = new DialerMethod<KillAgentArgs, int>(this, (s, a) => Task.FromResult(0));

            SetCampaign = new DialerMethod<SetCampaignArgs, int>(this, (s, a) => Task.FromResult(0));

            SetGroups = new DialerMethod<SetGroupsArgs, int>(this, (s, a) => Task.FromResult(0));

            GoReady = new DialerMethod<GoReadyArgs, int>(this, (s, a) => Task.FromResult(0));

            GoNotReady = new DialerMethod<GoNotReadyArgs, int>(this, async (s, a) => await s.SendAgentStateAsync(a, AgentState.NOTREADY));

            IsPersonModeSupported =
                new DialerMethod<IsPersonModeSupportedArgs, bool>(this, (s, a) =>
                {
                    var dialer = s.Context.Dialers.Values.Single(x => x.Id == a.DialerId).Data;
                    return Task.FromResult(dialer.SupportedPersonModes.Contains(a.Mode.ToString()));
                });

            CompleteCall = new DialerMethod<CompleteCallArgs, int>(this, (s, a) => Task.FromResult(0));

            CompletePreview = new DialerMethod<CompletePreviewArgs, int>(this, (s, a) => Task.FromResult(0));

            SendNumberToAgent =
                new DialerMethod<SendNumberToAgentArgs, int>(this, async (s, a) => await s.SendOutcomeAsync(a, CallOutcome.Connected));

            ConnectInboundCallToAgent = new DialerMethod<ConnectInboundCallToAgentArgs, int>(this, async (s, a) => await s.SendOutcomeAsync(a, CallOutcome.Connected));

            DropInboundCall = new DialerMethod<DropInboundCallArgs, int>(this, (s, a) => Task.FromResult(0));

            Redial = new DialerMethod<RedialArgs, int>(this, async (s, a) => await s.SendOutcomeAsync(a, CallOutcome.Connected));

            Hangup = new DialerMethod<HangupArgs, int>(this,
                async (s, a) => await s.SendOutcomeAsync(a, CallOutcome.InterruptedByInterviewer));

            SetNextInterview = new DialerMethod<SetNextInterviewArgs, int>(this, (s, a) => Task.FromResult(0));

            StartPlayback = new DialerMethod<StartPlaybackArgs, Telephony_StartPlaybackResponse>(this, (s, a) => Task.FromResult(new Telephony_StartPlaybackResponse() { Telephony_StartPlaybackResult = 0 }));

            RegisterAgentSoftphone = new DialerMethod<RegisterAgentSoftphoneArgs, Telephony_RegisterAgentSoftphoneResponse>(this, (s, a) => Task.FromResult(new Telephony_RegisterAgentSoftphoneResponse() { Telephony_RegisterAgentSoftphoneResult = 0 }));

            StopPlayback = new DialerMethod<int, int>(this, (s, a) => Task.FromResult(0));

            PauseOrResumePlayback = new DialerMethod<int, int>(this, (s, a) => Task.FromResult(0));

            TransferStart = new DialerMethod<TransferStartArgs, int>(this, async (s, a) => await s.StartTransferAsync(a));

            TransferSetTarget = new DialerMethod<TransferSetTargetArgs, int>(this, async (s, a) => await s.SetTransferTargetAsync(a));

            TransferSetConnectionState = new DialerMethod<TransferSetConnectionStateArgs, int>(this, async (s, a) => await s.SetTransferConnectionStateAsync(a));

            TransferComplete = new DialerMethod<TransferCompleteArgs, int>(this, (s, a) => Task.FromResult(0));

            TransferCancel = new DialerMethod<TransferCancelArgs, int>(this, (s, a) => Task.FromResult(0));

            StartCustomIvrInterview = new DialerMethod<StartCustomIvrInterviewArgs, int>(this, (s, a) => Task.FromResult(0));
        }

        public void FixNotificationId()
        {
            FixedNotificationId = Guid.NewGuid().ToString("N");
        }

        private string GetNotificationId()
        {
            return string.IsNullOrEmpty(FixedNotificationId) ? Guid.NewGuid().ToString("N") : FixedNotificationId;
        }

        public async Task<int> SendAgentStateAsync(int dialerId, int agentId, long campaignId, AgentState agentState)
        {
            await Notificator.AgentStateAsync(new AgentStateNotificationData
            {
                Id = GetNotificationId(),
                CompanyId = Context.Company.Id,
                DialerId = dialerId,
                TenantId = "",
                CampaignId = campaignId,
                PersonId = agentId,
                AgentState = agentState
            });

            return 0;
        }

        public async Task<int> SendCallOutcomeAsync(int dialerId, int agentId, long campaignId, string contactId, long callId, string tenantId, CallOutcome callOutcome, string dialerCallerId = null, int ringTime = 0, Dictionary<string, string> callOutcomeMetadata = null)
        {
            await Notificator.CallOutcomeAsync(new CallOutcomeNotificationData {
                Id = GetNotificationId(),
                CompanyId = Context.Company.Id,
                DialerId = dialerId,
                TenantId = tenantId,
                CampaignId = campaignId,
                PersonId = agentId,
                ContactId = contactId,
                CallId = callId,
                CallOutcome = callOutcome,
                DialerCallerId = dialerCallerId,
                RingTime = ringTime,
                CallOutcomeMetadata = callOutcomeMetadata
            });

            return 0;
        }

        public async Task<int> SendScreenPopAsync(int dialerId, int agentId, long campaignId, string contactId, long callId, string customerId, DialingMode callDialingMode)
        {
            await Notificator.ScreenPopAsync(new ScreenPopNotificationData
            {
                Id = GetNotificationId(),
                CompanyId = Context.Company.Id,
                DialerId = dialerId,
                CampaignId = campaignId,
                PersonId = agentId,
                ContactId = contactId,
                CallId = callId,
                CustomerId = customerId,
                CallDialingMode = callDialingMode
            });
            return 0;
        }

        public Dictionary<string, TransferStateNotificationData> Transfers = new Dictionary<string, TransferStateNotificationData>();

        public async Task<int> StartTransferAsync(TransferStartArgs args)
        {
            var dial = await _activeDialQueries.TryGetByTransferId(Context.Company.Id, args.TransferId);
            var dialState = JsonSerializer.Deserialize<ConsoleTransferState>(dial.JsonTransferState);

            var transferStart = TransferStart.History.Single(x => x.TransferId == args.TransferId);

            var state = new TransferStateNotificationData()
            {
                Id = GetNotificationId(),
                TransferId = args.TransferId,
                CompanyId = Context.Company.Id,
                DialerId = transferStart.DialerId,
                Initiator = dialState.Initiator,
                Respondent = dialState.Respondent,
                Target = dialState.Target
            };

            await SendTransferStateAsync(args.TransferId, state);
            return 0;
        }

        public async Task<int> SetTransferConnectionStateAsync(TransferSetConnectionStateArgs args)
        {
            var state = Transfers[args.TransferId];
            state.ConnectionState = (Confirmit.NetCore.Cati.Framework.Common.ConnectionState)args.State;
            await SendTransferStateAsync(args.TransferId, state);
            return 0;
        }

        public async Task<int> SetTransferTargetAsync(TransferSetTargetArgs args)
        {
            var state = Transfers[args.TransferId];
            if (args.TargetType == TargetType.AgentGroup)
            {
                state.Target.ParticipantType = ParticipantType.AgentGroup;
                state.Target.Resource = args.TargetResource;
                state.Target.DialingState = DialingState.Waiting;
                state.Target.DialingStateOutcome = DialingStateOutcome.NotDefined;
            }
            else if (args.TargetType == TargetType.Agent)
            {
                var personId = int.Parse(args.TargetResource);
                state.Target.ParticipantType = ParticipantType.Agent;
                state.Target.Resource = (await _personQueries.TryGetByIdAsync(Context.Company.Id, personId)).Name;
                state.Target.DialingState = DialingState.Connected;
                state.Target.DialingStateOutcome = DialingStateOutcome.Connected;
            }

            await SendTransferStateAsync(args.TransferId, state);

            if (args.TargetType == TargetType.Agent)
            {
                var dial = await _activeDialQueries.TryGetByTransferId(Context.Company.Id, args.TransferId);
                await SendCallOutcomeAsync(dial.DialerId, int.Parse(args.TargetResource), dial.CampaignId,
                        dial.InterviewId.ToString(), dial.CallId,
                        state.CompanyId.ToString(), CallOutcome.Connected);
            }
            return 0;
        }

        public async Task<int> SendTransferStateAsync(string transferId, TransferStateNotificationData state)
        {
            Transfers[transferId] = state;

            //simulate CATI backend
            var dial = await _activeDialQueries.TryGetByTransferId(Context.Company.Id, transferId);
            dial.JsonTransferState = JsonSerializer.Serialize(state);

            await Notificator.TransferStateAsync(state);

            return 0;
        }

        public Call GetCall(int surveyId, int interviewId)
        {
            return _serviceProvider.GetService<MemoryCallQueries>().GetCallEntity(surveyId, interviewId);
        }

        public async Task<int> SendCallDroppedByRespondentAsync(int dialerId, int agentId, long campaignId, long callId)
        {
            await Notificator.CallDroppedByRespondentAsync(new CallDroppedByRespondentNotificationData
            {
                Id = GetNotificationId(),
                CompanyId = Context.Company.Id,
                DialerId = dialerId,
                CampaignId = campaignId,
                PersonId = agentId,
                CallId = callId,
            });

            return 0;
        }
    }

    public static class DialerSimulatorExtensions
    {
        public static async Task<int> SendReadyAgentStateAsync(this DialerSimulator simulator, LoginArgs args)
        {
            return await simulator.SendAgentStateAsync(args, AgentState.READY);
        }
        public static async Task<int> SendLoggedOutAgentStateAsync(this DialerSimulator simulator, LoginArgs args)
        {
            return await simulator.SendAgentStateAsync(args, AgentState.LOGGEDOUT);
        }

        public static async Task<int> SendAgentStateAsync(this DialerSimulator simulator, LoginArgs args, AgentState agentState)
        {
            return await simulator.SendAgentStateAsync(args.DialerId, int.Parse(args.AgentId), args.CampaignId, agentState);
        }

        public static async Task<int> SendAgentStateAsync(this DialerSimulator simulator, LogoutArgs args, AgentState agentState)
        {
            return await simulator.SendAgentStateAsync(args.DialerId, int.Parse(args.AgentId), args.CampaignId, agentState);
        }

        public static async Task<int> SendAgentStateAsync(this DialerSimulator simulator, string personTag, AgentState agentState)
        {
            var person = simulator.Context.Persons[personTag];
            var args = simulator.Login.History.FindLast(x => x.AgentId == person.Id.ToString());
            return await simulator.SendAgentStateAsync(args, agentState);
        }

        public static async Task<int> SendAgentStateAsync(this DialerSimulator simulator, GoNotReadyArgs args, AgentState agentState)
        {
            return await simulator.SendAgentStateAsync(args.DialerId, int.Parse(args.AgentId), args.CampaignId, agentState);
        }

        public static async Task<int> SendOutcomeAsync(this DialerSimulator simulator, SendNumberToAgentArgs args, CallOutcome callOutcome)
        {
            var companyId = simulator.Context.Company.Id.ToString();

            return await simulator.SendCallOutcomeAsync(args.DialerId, int.Parse(args.AgentId), args.CampaignId,
                args.ContactId.ToString(), args.CallId, companyId, callOutcome);
        }

        public static async Task<int> SendOutcomeAsync(this DialerSimulator simulator, ConnectInboundCallToAgentArgs args, CallOutcome callOutcome)
        {
            var companyId = simulator.Context.Company.Id.ToString();

            return await simulator.SendCallOutcomeAsync(args.DialerId, args.CallInfo.agentId, args.CampaignId,
                args.CallInfo.interviewId.ToString(), args.CallInfo.callId, companyId, callOutcome);
        }

        public static async Task<int> SendOutcomeAsync(this DialerSimulator simulator, RedialArgs args, CallOutcome callOutcome)
        {
            var companyId = simulator.Context.Company.Id.ToString();

            return await simulator.SendCallOutcomeAsync(args.DialerId, int.Parse(args.AgentId), args.CampaignId,
                args.ContactId.ToString(), args.CallId, companyId, callOutcome);
        }

        public static async Task<int> SendOutcomeAsync(this DialerSimulator simulator, HangupArgs args, CallOutcome callOutcome)
        {
            var companyId = simulator.Context.Company.Id.ToString();
            var sendNumberArgs = simulator.SendNumberToAgent.History.Last(x => x.AgentId == args.AgentId);

            return await simulator.SendOutcomeAsync(sendNumberArgs, callOutcome);
        }

        public static async Task<int> SendOutcomeAsync(this DialerSimulator simulator, string personTag, string dialerTag, string surveyTag, string interviewTag, CallOutcome callOutcome, string dialerCallerId = null, int ringTime = 0, Dictionary<string, string> callOutcomeMetadata = null)
        {
            var survey = simulator.Context.Surveys[surveyTag];
            var person = simulator.Context.Persons[personTag];
            var interview = simulator.Context.Interviews[interviewTag];
            var dialer = simulator.Context.Dialers[dialerTag];
            var call = simulator.GetCall(survey.SurveyId, interview.Id);

            return await simulator.SendCallOutcomeAsync(
                dialer.Id,
                person.Id,
                Converter.ProjectId2CampaingId(survey.ProjectId),
                interview.Id.ToString(),
                call.Id,
                simulator.Context.Company.Id.ToString(),
                callOutcome,
                dialerCallerId, 
                ringTime, 
                callOutcomeMetadata
            );
        }

        public static async Task<int> SendOutcomeConnectedAsync(this DialerSimulator simulator, string personTag, string dialerTag, string surveyTag, string interviewTag, string dialerCallerId = null, int ringTime = 0, Dictionary<string, string> callOutcomeMetadata = null)
        {
            return await simulator.SendOutcomeAsync(personTag, dialerTag, surveyTag, interviewTag, CallOutcome.Connected, dialerCallerId, ringTime, callOutcomeMetadata);
        }

        public static async Task<int> SendScreenPopAsync(this DialerSimulator simulator, string dialerTag, string personTag, string surveyTag, string interviewTag, DialingMode callDialingMode, int? predefinedCallId = null)
        {
            var dialer = simulator.Context.Dialers[dialerTag];
            var person = simulator.Context.Persons[personTag];
            var survey = simulator.Context.Surveys[surveyTag];
            var interview = simulator.Context.Interviews[interviewTag];

            return await simulator.SendScreenPopAsync(
                dialer.Id,
                person.Id,
                Converter.ProjectId2CampaingId(survey.ProjectId),
                interview.Id.ToString(),
                predefinedCallId ?? MemoryCallQueries.GetCallId(interview.Id, survey.SurveyId), simulator.Context.Company.Id.ToString(),
                callDialingMode);
        }

        public static async Task<int> SendScreenPopForPreviewDialingModeAsync(this DialerSimulator simulator, string dialerTag,
            string personTag, string surveyTag, string interviewTag)
        {
            return await SendScreenPopAsync(simulator, dialerTag, personTag, surveyTag, interviewTag, DialingMode.Preview);
        }

        public static async Task<int> SendScreenPopForPreviewDialingModeForNonExistCallAsync(this DialerSimulator simulator, string dialerTag,
            string personTag, string surveyTag, string interviewTag, int callId)
        {
            return await SendScreenPopAsync(simulator, dialerTag, personTag, surveyTag, interviewTag, DialingMode.Preview, callId);
        }

        public static async Task<int> SendCallDroppedByRespondentAsync(this DialerSimulator simulator, string personTag, string dialerTag, string surveyTag, string interviewTag)
        {
            var survey = simulator.Context.Surveys[surveyTag];
            var person = simulator.Context.Persons[personTag];
            var interview = simulator.Context.Interviews[interviewTag];
            var dialer = simulator.Context.Dialers[dialerTag];
            var call = simulator.GetCall(survey.SurveyId, interview.Id);

            return await simulator.SendCallDroppedByRespondentAsync(
                dialer.Id,
                person.Id,
                Converter.ProjectId2CampaingId(survey.ProjectId),
                call.Id
            );
        }
    }
}
