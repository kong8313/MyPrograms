using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using CallInfo = Confirmit.CatiInterviewer.WorkflowEngine.Models.CallInfo;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ICallQueries
    {
        Task<Call> GetAsync(int companyId, int surveyId, int interviewId);
        Task Schedule(int companyId, int defaultTimezoneId, int endOfShiftThreshold);
        Task<(bool isLock, Call call)> GetCallWithTryLock(int companyId, int surveyId, int interviewId, CallLockMode lockMode, CallMode callMode);
        Task<Call> GetCallInfo(int companyId, int callId);
        Task<int> GetLoggedInCallResourceCount(int companyId, int resourceId, int surveyId);
        Task ReleaseCall(int companyId, int surveyId, int interviewId);
        Task AddCallAsync(int companyId, CallCenterInfo callCenter, CallInfo call, int extendedStatus, OperationType operationType, int fcdBehaviorAlgorithm);
    }
}