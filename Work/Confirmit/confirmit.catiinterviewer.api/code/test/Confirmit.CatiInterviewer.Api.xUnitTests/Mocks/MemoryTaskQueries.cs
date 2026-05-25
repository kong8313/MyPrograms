using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryTaskQueries : ITaskQueries
    {
        private readonly Dictionary<int, DbTask> _tasks = new Dictionary<int, DbTask>();

        private readonly MemoryCallQueries _memoryCallQueries;
        private readonly TestContext _context;

        public MemoryTaskQueries(MemoryCallQueries memoryCallQueries, TestContext context)
        {
            _memoryCallQueries = memoryCallQueries;
            _context = context;
        }

        public Task<IEnumerable<DbTask>> GetWebConsolePersonsWithNoCallsAsync(int companyId)
        {
            return Task.FromResult(_tasks.Values.Where(x => x.InterviewState == 0));
        }

        public Task<IEnumerable<DbTask>> GetTasksWithExpiredTransferFromIvrAsync(int companyId, DateTime transferExpiredTime)
        {
            return Task.FromResult(_tasks.Values.Where(x => !x.IsWebConsole && x.InterviewState == 9 && x.TimeStateChanged > transferExpiredTime));
        }

        public Task<IEnumerable<DbTask>> GetWebConsolePersonsByInterviewAsync(IDbConnection connection, int company,
            int surveyId, int interviewId)
        {
            return Task.FromResult(_tasks.Values.Where(x => x.SurveySID == surveyId && x.InterviewID == interviewId));
        }

        public Task<DbTask> TryGetByPersonIdAsync(int companyId, int personId)
        {
            return Task.FromResult(_tasks.Values.SingleOrDefault(x => x.PersonSID == personId));
        }

        public Task<DbTask> TryGetByPersonIdWithXLockAsync(IDbConnection connection, IDbTransaction transaction,
            int personId)
        {
            return Task.FromResult(_tasks.Values.SingleOrDefault(x => x.PersonSID == personId));
        }

        public Task InsertAsync(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            _tasks[task.PersonSID] = task;
            return Task.FromResult(1);
        }

        public Task TryUpdateAsync(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            _tasks[task.PersonSID] = task;
            return Task.FromResult(1);
        }

        public Task TryDeleteByPersonIdAsync(IDbConnection connection, IDbTransaction transaction, int personId)
        {
            _tasks.Remove(personId);
            return Task.FromResult(1);
        }

        public Task<int> GetLoggedInInterviewersCount(int companyId)
        {
            return Task.FromResult(_tasks.Count);
        }

        public DbTask TryGetByPersonId(IDbConnection connection, IDbTransaction transaction, int personId)
        {
            return _tasks.Values.SingleOrDefault(x => x.PersonSID == personId);
        }

        public void Insert(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            _tasks[task.PersonSID] = task;
        }

        public void TryUpdate(IDbConnection connection, IDbTransaction transaction, DbTask task)
        {
            _tasks[task.PersonSID] = task;
        }

        public void TryDeleteByPersonId(IDbConnection connection, IDbTransaction transaction, int personId)
        {
            _tasks.Remove(personId);
        }

        public Task<DateTime> GetTimeCallDeliveredByPersonId(IDbConnection connection, int personId)
        {
            return Task.FromResult(DateTime.UtcNow);
        }

        public Task SetLinkedInterviewToTask(string personTag, string interviewTag)
        {
            var personId = _context.Persons[personTag].Id;
            var task = _tasks.Values.SingleOrDefault(x => x.PersonSID == personId);
            var interview = _context.Interviews[interviewTag];
            var call = _memoryCallQueries.GetCallEntity(interview.Survey.SurveyId,
                interview.Id);
            _memoryCallQueries.Calls.First(x => x.Value.Id == call.Id).Value.CallState = CallState.Scheduled;
            call.CallState = CallState.Scheduled;

            task.LinkedCallId = call.Id;
            return Task.CompletedTask;
        }
    }
}