using System;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.NetCore.Cati.Framework.Common;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface ITaskQueries
    {
        Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int personId);
        Task<InterviewerActivityData> GetInterviewerActivityData(int companyId, int surveyId, int interviewId);
        Task<List<InterviewerWithGroups>> GetInterviewersInSpecificState(int companyId, int minDurationInMinutes, int callCenterId, InterviewState interviewState);
        Task<List<InterviewerWithGroups>> GetInterviewersInWaitingCallState(int companyId, int minDurationInMinutes, int callCenterId);
        Task<BvTasks> GetByPerson(int companyId, int personId);
        Task UpdateContext(int companyId, int personId, string jsonContext);
        Task<int?> SetNextInterviewForPerson(int companyId, int interviewerId, int surveyId, int interviewId, int assignmentListMode);
        Task UpdateLinkedCallId(int companyId, int personId, int? linkedCallId);
        Task<int?> SetNextLinkedInterviewToPrevious(int companyId, int interviewerId, int surveyId, int interviewId, int assignmentListMode);
        Task UpdateActiveQuestion(int companyId, string projectId, int interviewerId, string questionId, DateTime showTime);
        Task<int> GetActiveInterviewersCountBySurvey(int companyId, int surveyId);
    }
}
