using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IInterviewService
    {
        Task<LookupCallInfo> LookupAsync(int companyId, int personId, LookupInterviewSettings settings);
        Task<CallInfo> GetCallAsync(int companyId, int surveyId, int interviewId);
        Task<CallInfo> GetCallAsync(int companyId, int callId);
        Task<InterviewInfo> GetInterviewAsync(int companyId, int surveyId, int interviewId);
        Task<int> IncrementCallAttemptCount(SurveyInfo survey, InterviewInfo interview);
        Task<int> GetCallAttemptCount(string projectId, int interviewId);
        Task CompleteInterviewAsync(int companyId, SurveyInfo survey, InterviewInfo interview, CompleteInterviewParameters parameters);
        Task<IEnumerable<InterviewHistoryEntry>> GetRedoMenuItems(int personId, string projectId,
            int interviewLanguageId, string interviewSid, int interviewId, string domain, int companyId, bool isEnforceCatiHostnameEnabled);
        Task<int?> CreateNewInterview(int companyId, string projectId, PersonInfo person);
        Task<LookupInterviewInfo> GetLookupInterview(int companyId, CallInfo call, CallOutcome callOutcome);
        Task<DeliveredInterviewInfo> GetDeliveredInterview(int companyId, int personId, LookupInterviewInfo lookup, bool hasAudio, int? preferredLanguageId, bool isEnforceCatiHostnameEnabled);
        Task<(bool isLock, CallInfo call)> GetCallWithTryLock(int companyId, int callId,
            CallLockMode lockMode, CallMode callMode);
        Task ReleaseCall(int companyId, int surveyId, int interviewId);
        Task<int> GetNextLinkedInterviewSessionId(int companyId);
        Task TransferCallAsync(int companyId, CallCenterInfo callCenter, SurveyInfo survey, CallInfo call, ActiveDial dial, CallState state, PersonGroupInfo group);
        Task TransferCancel(int companyId, CallCenterInfo callCenter, CallInfo call, ActiveDial dial);
        Task TransferComplete(int companyId, CallCenterInfo callCenter, CallInfo call, ActiveDial dial);
        Task<bool> IsBlackListEnabledAndTelephoneNumberInBlacklist(int companyId, int surveyId, int interviewId, string telephoneNumber = null);
        Task SetInterviewStatusToBlackList(int companyId, int surveyId, int interviewId);
        Task SetCallStateAsToBeDeleted(int companyId, int surveyId, int interviewId);
        Task<int?> GetItsFromSurvey(string projectId, int interviewId);
        Task<(int?, string)> GetItsAndStatusFromSurvey(string projectId, int interviewId);
    }
}
