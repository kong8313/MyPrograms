using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.NetCore.Cati.Framework.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.Mocks
{
    public class MemoryTaskQueries : ITaskQueries
    {
        private readonly Dictionary<int, List<string>> _inMemoryInterviewers = new Dictionary<int, List<string>>() {
            { (int)InterviewState.NO_CALLS, new List<string>() { "NoCalls1", "NoCalls2" } },
            { (int)InterviewState.WAITING, new List<string>() { "Waiting1", "Waiting2" } },
            { (int)InterviewState.SELECTING, new List<string>() { "Selecting1", "Selecting2" } }
        };
        public Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int personId)
        {
            throw new NotImplementedException();
        }

        public Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int surveyId, int interviewId)
        {
            throw new NotImplementedException();
        }

        public Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId, InterviewState interviewState)
        {
            return Task.FromResult(_inMemoryInterviewers[(int)interviewState]
                .Select(x => new InterviewerWithGroups() { 
                    Name = x,
                    GroupNames = new string[1] { $"{x}Group" }
                }).ToList());
        }

        public Task<List<InterviewerWithGroups>> GetInterviewersInWaitingCallState(int companyId, int minDurationInMinutes, int callCenterId)
        {
            return Task.FromResult(_inMemoryInterviewers[(int)InterviewState.WAITING]
                .Select(x => new InterviewerWithGroups()
                {
                    Name = x,
                    GroupNames = new string[1] { $"{x}Group"}
                }).ToList());
        }

        public Task<BvTasks> GetByPerson(int companyId, int personId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateContext(int companyId, int personId, string jsonContext)
        {
            throw new NotImplementedException();
        }

        public Task<int?> SetNextInterviewForPerson(int companyId, int interviewerId, int surveyId, int interviewId, int assignmentListMode)
        {
            throw new NotImplementedException();
        }

        public Task UpdateLinkedCallId(int companyId, int personId, int? linkedCallId)
        {
            throw new NotImplementedException();
        }

        public Task<int?> SetNextLinkedInterviewToPrevious(int companyId, int interviewerId, int surveyId, int interviewId,
            int assignmentListMode)
        {
            throw new NotImplementedException();
        }

        public Task UpdateActiveQuestion(int companyId, string projectId, int interviewerId, string questionId, DateTime showTime)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetActiveInterviewersCountBySurvey(int companyId, int surveyId)
        {
            throw new NotImplementedException();
        }
    }
}
