using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ITimeBreaksHistoryQueries
    {
        Task StartInterviewerBreakAsync(int companyId, int interviewerId, int callCenterId, int surveyId, int breakTypeId, DialType dialType, int? sessionId);
        Task FinishInterviewerBreakAsync(int companyId, int interviewerId);
        Task<int> GetPersonTotalBreakTime(int companyId, int interviewerId, DateTime startTime, DateTime endTime);
    }
}