using System;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.Providers
{
    public class ConsoleStateReducer : IConsoleStateReducer, IConsoleStateProvider
    {
        private readonly ISqlConnectionProvider _connectionProvider;
        private readonly ITaskQueries _taskQueries;
        private readonly ConsoleStateService _consoleStateService;
        private readonly DatabaseRetryCaller _databaseRetryCaller;
        private readonly ISystemSettingsCache _systemSettingsCache;

        public ConsoleStateReducer(
            ISqlConnectionProvider connectionProvider,
            ITaskQueries taskQueries,
            ConsoleStateService consoleStateService,
            DatabaseRetryCaller databaseRetryCaller,
            ISystemSettingsCache systemSettingsCache)
        {
            _connectionProvider = connectionProvider;
            _taskQueries = taskQueries;
            _consoleStateService = consoleStateService;
            _databaseRetryCaller = databaseRetryCaller;
            _systemSettingsCache = systemSettingsCache;
        }

        public async Task<ConsoleState> ReduceAsync(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer)
        {
            return await _databaseRetryCaller.CallAsync(() => ReduceInternalAsync(companyId, personId, reducer));
        }
        
        private bool IsOptimisticConcurrencyEnabled(int companyId)
        {
            return _systemSettingsCache.Get("Console.BBCC.OptimisticConcurrency", companyId, bool.Parse);
        }
        
        private async Task<ConsoleState> ReduceInternalAsync(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer)
        {
            ConsoleState state;
            if (IsOptimisticConcurrencyEnabled(companyId))
            {
                state = ReduceWithoutDbLock(companyId, personId, reducer);                
            }
            else
            {
                state = await ReduceWithDbLockAsync(companyId, personId, reducer);                
            }
            return state;
        }

        private async Task<ConsoleState> ReduceWithDbLockAsync(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer)
        {
            using (var connection = _connectionProvider.GetConnectionForSpecificCompany(companyId))
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    var prevTask = await _taskQueries.TryGetByPersonIdWithXLockAsync(connection, transaction, personId);
                    var state = _consoleStateService.ConvertFromTask(prevTask);

                    state = reducer(state);

                    var nextTask = _consoleStateService.ConvertToTask(state);

                    if (prevTask == null && nextTask != null)
                    {
                        await _taskQueries.InsertAsync(connection, transaction, nextTask);
                    }
                    else if (prevTask != null && nextTask == null)
                    {
                        await _taskQueries.TryDeleteByPersonIdAsync(connection, transaction, personId);
                    }
                    else if (prevTask != null && nextTask != null)
                    {
                        await _taskQueries.TryUpdateAsync(connection, transaction, nextTask);
                    }

                    transaction.Commit();
                    return state;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        
        private ConsoleState ReduceWithoutDbLock(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer)
        {
            // Here we use optimistic concurrency control to detect and prevent lost updates.
            // This allows to not obtain database locks, but instead - rerun the transaction if there is a conflict.
            // When 'Snapshot' transaction isolation level is used - SQL Server will throw SqlException if another
            // transaction updated the same data while this one was running. We will re-run this method in that case
            // (there is a retry in ReduceAsync method here).
            // https://www.red-gate.com/simple-talk/sql/t-sql-programming/developing-modifications-that-survive-concurrency/

            // This lock helps to maintain order of events processing when there are several events generated in a single operation.
            // Without this lock such events may conflict with each other, leading to unnecessary retries and also
            // causing unpredictable results if executed in unexpected order.
            // It locks only within a single process, so it does not prevent updates from other processes and servers.
            lock (string.Intern($"ReduceLock_{companyId}_{personId}"))
            {
                using (var connection = _connectionProvider.GetConnectionForSpecificCompany(companyId))
                using (var transaction = connection.BeginTransaction(IsolationLevel.Snapshot))
                {
                    try
                    {
                        // We don't use async methods here because it is not compatible with lock statement.
                        var prevTask = _taskQueries.TryGetByPersonId(connection, transaction, personId);
                        var state = _consoleStateService.ConvertFromTask(prevTask);

                        state = reducer(state);

                        var nextTask = _consoleStateService.ConvertToTask(state);

                        if (prevTask == null && nextTask != null)
                        {
                            _taskQueries.Insert(connection, transaction, nextTask);
                        }
                        else if (prevTask != null && nextTask == null)
                        {
                            _taskQueries.TryDeleteByPersonId(connection, transaction, personId);
                        }
                        else if (prevTask != null && nextTask != null)
                        {
                            _taskQueries.TryUpdate(connection, transaction, nextTask);
                        }

                        transaction.Commit();
                        return state;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<ConsoleState> GetAsync(int companyId, int personId)
        {
            DbTask task = await _taskQueries.TryGetByPersonIdAsync(companyId, personId);

            return _consoleStateService.ConvertFromTask(task);
        }
    }
}
