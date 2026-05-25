using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IHistoryService
    {
        Task<int> AddLoginRecord(PersonInfo person);
        Task AddLogoutRecord(int? sessionId);

        Task<int> AddCompleteInterviewRecord(PersonInfo statePerson, DateTime interviewCompleteTime,
            int waitingDurationSeconds, int displayTimeMilliseconds, int interviewDurationSeconds, int openEndReviewDurationSeconds,
            int? previewDurationSeconds, int connectedTimeSeconds, int wrapTimeSeconds,
            InterviewInfo interview, string projectId, int its, int? appointmentId, int? linkedInterviewSessionId, int? callAttemptNumber, DialHistory[] dialHistories, DialType dialType, int? sessionId);

        Task AddBreakStartedRecord(PersonInfo statePerson, int surveyId, int breakTypeId, int? sessionId);
        Task AddBreakFinishedRecord(PersonInfo person);
    }
}
