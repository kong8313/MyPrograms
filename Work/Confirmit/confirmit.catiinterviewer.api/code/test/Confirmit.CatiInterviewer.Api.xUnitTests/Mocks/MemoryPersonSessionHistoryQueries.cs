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
    public class MemoryPersonSessionHistoryQueries : IPersonSessionHistoryQueries
    {
        public class PersonSessionHistory
        {
            public int Id { get; set; }
            public int CompanyId { get; set; }
            public int InterviewerId { get; set; }
            public int CallCenterId { get; set; }
            public DateTime LoginTime { get; set; }
            public DateTime? LogoutTime { get; set; }
            public DialType DialType { get; set; }
            public string InterviewerName { get; set; }
        }

        private readonly TestContext _context;
        private readonly ITimeService _timeService;

        private readonly List<PersonSessionHistory> _sessionHistories = new List<PersonSessionHistory>();

        public MemoryPersonSessionHistoryQueries(TestContext context, ITimeService timeService)
        {
            _context = context;
            _timeService = timeService;
        }

        public Task<int> InsertStartSessionAsync(int companyId, int callCenterId, int interviewerId, DialType dialType, string interviewerName)
        {
            var utcNow = _timeService.GetUtcNow();
            var id = _context.GetNextId();

            _sessionHistories.Add(new PersonSessionHistory
            {
                Id = id,
                CompanyId = companyId,
                InterviewerId = interviewerId,
                CallCenterId = callCenterId,
                LoginTime = utcNow,
                DialType = dialType,
                InterviewerName = interviewerName,
            });
            return Task.FromResult(id);
        }

        public Task InsertStopSessionAsync(int sessionId)
        {
            var sessionHistory = _sessionHistories.Single(x => x.Id == sessionId);

            sessionHistory.LogoutTime = _timeService.GetUtcNow();

            return Task.FromResult(1);
        }

        public Task<int> GetLogonTime(int companyId, DateTime startDate, DateTime endDate, int personId)
        {
            throw new NotImplementedException();
        }

        public Task<PersonSessionHistory> GetLastAsync(int companyId, int interviewerId)
        {
            var result = _sessionHistories
                .Where(x => x.CompanyId == companyId &&
                            x.InterviewerId == interviewerId)
                .OrderByDescending(x => x.LoginTime)
                .FirstOrDefault();
            return Task.FromResult(result);
        }
    }
}