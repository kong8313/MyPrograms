using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryTimeBreaksHistoryQueries : ITimeBreaksHistoryQueries
    {
        public class BreakHistory
        {
            public int CompanyId { get; set; }
            public int InterviewerId { get; set; }
            public int SurveyId { get; set; }
            public int BreakTypeId { get; set; }
            public DateTime StartTime { get; set; }
            public int? Duration { get; set; }
            public int DialType { get; set; }
            public int? SessionId { get; set; }
        }

        private readonly TestContext _context;
        private readonly ITimeService _timeService;

        private readonly List<BreakHistory> _breakHistories = new List<BreakHistory>();

        public MemoryTimeBreaksHistoryQueries(TestContext context, ITimeService timeService)
        {
            _context = context;
            _timeService = timeService;
        }

        public Task StartInterviewerBreakAsync(int companyId, int interviewerId, int callCenterId, int surveyId, int breakTypeId, DialType dialType, int? sessionId)
        {
            var startTime = _timeService.GetUtcNow();
            _breakHistories.Add(new BreakHistory
            {
                CompanyId = companyId,
                InterviewerId = interviewerId,
                SurveyId = surveyId,
                BreakTypeId = breakTypeId,
                StartTime = startTime,
                DialType = (int)dialType,
                SessionId = sessionId
            });
            return Task.FromResult(1);
        }

        public Task FinishInterviewerBreakAsync(int companyId, int interviewerId)
        {
            var breakHistory = _breakHistories
                .OrderByDescending(x => x.StartTime)
                .FirstOrDefault(x => x.CompanyId == companyId && x.InterviewerId == interviewerId);

            if (breakHistory == null)
                throw new NullReferenceException("No break history found");

            var finishTime = _timeService.GetUtcNow();
            breakHistory.Duration = (int)(finishTime - breakHistory.StartTime).TotalSeconds;

            return Task.FromResult(1);
        }

        public Task<int> GetPersonTotalBreakTime(int companyId, int interviewerId, DateTime startTime, DateTime endTime)
        {
            throw new NotImplementedException();
        }

        public Task<BreakHistory> GetLastAsync(int companyId, int interviewerId)
        {
            var result = _breakHistories
                .Where(x => x.CompanyId == companyId && x.InterviewerId == interviewerId)
                .OrderByDescending(x => x.StartTime)
                .FirstOrDefault();
            return Task.FromResult(result);
        }
    }
}