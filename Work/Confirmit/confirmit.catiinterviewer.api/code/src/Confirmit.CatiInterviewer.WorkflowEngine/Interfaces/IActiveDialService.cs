using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IActiveDialService
    {
        Task<ActiveDial> CreateOutboundCall(int companyId, int dialerId, long campaignId, InterviewInfo interview,
            string telephoneNumber, int callId);

        Task<ActiveDial> GetByCallId(int companyId, int callId);

        Task Dial(int companyId, int personId, ActiveDial dial,
            DialerConfiguration dialer, SurveyInfo survey, InterviewInfo interview, CallInfo call,
            string telephoneNumber);

        Task AttachDial(IDispatcher dispatcher, ActiveDial dial);

        Task Redial(int companyId, int personId, long campaignId, ActiveDial dial, ConsoleTelephonyState state,
            bool isWholeInterviewRecordingEnabled, InterviewInfo interview, string telephoneNumber);

        Task OnDialNotifyOutcome(int companyId, int personId, ActiveDial dial, CallOutcomeData callOutcomeData);

        Task SetNextInterview(int companyId, int personId, long campaignId, ActiveDial dial, InterviewStatus status,
            CallInfo call);

        Task Hangup(int companyId, int personId, long campaignId, int interviewId, int callId, ConsoleTelephonyState state);

        Task KillAgent(int companyId, long campaignId, int personId, ConsoleTelephonyState state);

        Task CompleteCall(int companyId, int personId, ConsoleTelephonyState state, int dialerId, long campaignId,
            int agentId, int interviewId, int? callId, bool makeAgentReady, string breakName, InterviewStatus status,
            CallCompleteStatus callCompleteStatus);

        Task TransferStart(int companyId, int personId, ActiveDial dial, TransferType transferType,
            ConsoleTransferState transferState);

        Task TransferSetConnectionState(int companyId, int personId, ActiveDial dial, ConnectionState connectionState);

        Task TransferSetTarget(int companyId, ActiveDial dial, TargetType targetType, string resource,
            bool borrowAgentsFromAllCampaigns, IDispatcher dispatcher);

        Task TransferComplete(int companyId, int personId, ActiveDial dial);

        Task TransferCancel(int companyId, int personId, ActiveDial dial);

        Task<ActiveDial> CreateOutboundCall(int companyId, int dialerId, string projectId, long campaignId,
            long callId);

        ConnectionState GetInitialConnectionState(TransferType transferType);

        Task TransferConfirm(int companyId, int personId, ActiveDial dial);
    }
}
