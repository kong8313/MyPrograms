using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ITaskQueries
    {
        Task<IEnumerable<DbTask>> GetWebConsolePersonsWithNoCallsAsync(int companyId);
        Task<IEnumerable<DbTask>> GetTasksWithExpiredTransferFromIvrAsync(int companyId, DateTime transferExpiredTime);
        Task<IEnumerable<DbTask>> GetWebConsolePersonsByInterviewAsync(IDbConnection connection, int company,
            int surveyId, int interviewId);

        Task<DbTask> TryGetByPersonIdAsync(int companyId, int personId);

        Task<DbTask> TryGetByPersonIdWithXLockAsync(IDbConnection connection, IDbTransaction transaction,
            int personId);

        Task InsertAsync(IDbConnection connection, IDbTransaction sqlTransaction, DbTask task);
        Task TryUpdateAsync(IDbConnection connection, IDbTransaction sqlTransaction, DbTask task);
        Task TryDeleteByPersonIdAsync(IDbConnection connection, IDbTransaction sqlTransaction, int personId);
        Task<int> GetLoggedInInterviewersCount(int companyId);

        DbTask TryGetByPersonId(IDbConnection connection,
            IDbTransaction transaction, int personId);

        void Insert(IDbConnection connection, IDbTransaction transaction, DbTask task);
        void TryUpdate(IDbConnection connection, IDbTransaction transaction, DbTask task);
        void TryDeleteByPersonId(IDbConnection connection, IDbTransaction transaction, int personId);
        Task<DateTime> GetTimeCallDeliveredByPersonId(IDbConnection connection, int personId);

    }
}
