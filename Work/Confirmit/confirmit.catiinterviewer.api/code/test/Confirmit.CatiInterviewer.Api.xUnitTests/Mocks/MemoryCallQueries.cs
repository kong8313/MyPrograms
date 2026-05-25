using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryCallQueries : ICallQueries
    {
        private readonly TestContext _context;

        public MemoryCallQueries(TestContext context)
        {
            _context = context;
        }

        public Dictionary<string, Call> Calls { get; set; } = new Dictionary<string, Call>();

        public Task<Call> GetAsync(int companyId, int surveyId, int interviewId)
        {
            Call result = null;

            if (companyId == _context.Company.Id)
            {
                result = Calls.Values.FirstOrDefault(x => x.CallState != CallState.ToBeDeleted
                                                   && x.InterviewId == interviewId
                                                   && x.SurveyId == surveyId);
            }

            return Task.FromResult(result);
        }

        public Task Schedule(int companyId, int defaultTimezoneId, int endOfShiftThreshold)
        {
            throw new NotImplementedException();
        }

        public Task<(bool isLock, Call call)> GetCallWithTryLock(int companyId, int surveyId, int interviewId, CallLockMode lockMode, CallMode callMode)
        {
            Call result = null;
            bool isCallLocked = false;

            if (companyId == _context.Company.Id)
            {
                result = Calls.Values.FirstOrDefault(x => x.CallState != CallState.ToBeDeleted
                                                          && x.InterviewId == interviewId
                                                          && x.SurveyId == surveyId);

                if (result != null)
                {
                    isCallLocked = result.CallState != CallState.InterviewInProgress;
                    result.CallState = CallState.InterviewInProgress;
                }
            }

            return Task.FromResult((isCallLocked, result));
        }

        public Task<Call> GetCallInfo(int companyId, int callId)
        {
            Call result = null;

            if (companyId == _context.Company.Id)
            {
                result = Calls.Values.FirstOrDefault(x => x.Id == callId);
            }

            return Task.FromResult(result);
        }

        public Task<int> GetLoggedInCallResourceCount(int companyId, int resourceId, int surveyId)
        {
            throw new NotImplementedException();
        }

        public Task ReleaseCall(int companyId, int surveyId, int interviewId)
        {
            var call = Calls.Values.FirstOrDefault(x => x.SurveyId == surveyId && x.InterviewId == interviewId);
            call.CallState = CallState.Scheduled;
            return Task.CompletedTask;
        }

        public static int GetCallId(int interviewId, int surveyId)
        {
            return interviewId * 100000000 + surveyId;
        }

        public void DeleteCallForInterview(string interviewTag)
        {
            var interview = _context.Interviews[interviewTag];
            Calls.Values.First(x => x.InterviewId == interview.Id).CallState = CallState.ToBeDeleted;
        }

        public void LockCallForInterview(string interviewTag)
        {
            var interview = _context.Interviews[interviewTag];
            Calls.Values.First(x => x.InterviewId == interview.Id).CallState = CallState.InterviewInProgress;
        }

        public void AddCall(InterviewRef interview)
        {
            if (interview.Data.Call == null)
                return;

            var surveyId = interview.Survey.SurveyId;
            Calls[interview.Data.Tag] = new Call
            {
                Id = GetCallId(interview.Id, surveyId),
                CallState = interview.Data.Call.State,
                Resource = surveyId,
                ResourceType = CallExplicitType.Survey,
                InterviewId = interview.Id,
                SurveyId = surveyId,
                DialType = interview.Data.DialType
            };
        }

        public Call GetCallEntity(int surveyId, int interviewId)
        {
            return Calls.Values.FirstOrDefault(x => x.InterviewId == interviewId && x.SurveyId == surveyId);
        }

        public Task AddCallAsync(int companyId, CallCenterInfo callCenter, CallInfo call, int extendedStatus, OperationType operationType, int fcd)
        {
            var interview = _context.Interviews.Values.Single(x => x.Survey.SurveyId == call.SurveyId && x.Id == call.InterviewId);

            Calls.TryGetValue(interview.Data.Tag, out var original);

            Calls[interview.Data.Tag] = new Call
            {
                Id = call.Id == 0 ? GetCallId(interview.Id, interview.Survey.SurveyId) : call.Id,
                CallState = call.CallState,
                Priority = call.Priority,
                Resource = call.Resource,
                ResourceType = call.ResourceType,
                InterviewId = interview.Id,
                SurveyId = interview.Survey.SurveyId,
                DialType = interview.Data.DialType,
                ActiveDialId = original?.ActiveDialId ?? 0,
            };
            return Task.CompletedTask;
        }
    }
}
