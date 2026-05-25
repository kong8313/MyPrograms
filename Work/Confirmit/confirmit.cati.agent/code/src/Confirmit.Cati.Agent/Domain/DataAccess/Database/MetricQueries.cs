using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class MetricQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public MetricQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public class LoggedInInterviewersCounts
        {
            public int Live { get; init; }
            public int Ivr { get; init; }
        }

        public class AsyncOperationCounts
        {
            public AsyncOperationState State { get; init; }
            public AsyncOperationType OperationType { get; init; }
            public int Count { get; init; }
        }

        public async Task<LoggedInInterviewersCounts> GetLoggedInInterviewersCount(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var query = @"SELECT [0] AS Live, [1] AS Ivr
                            FROM  
                            (
                                SELECT BvPerson.Type
	                            FROM BvTasks WITH(NOLOCK) 
	                            INNER JOIN BvPerson WITH(NOLOCK) ON BvTasks.PersonSID = BvPerson.SID 
                            ) AS SourceTable  
                            PIVOT
                            (
                              COUNT(Type) FOR Type IN ([0], [1])  
                            ) AS PivotTable;";

            return await connection.QuerySingleOrDefaultAsync<LoggedInInterviewersCounts>(query) ??
                   new LoggedInInterviewersCounts();
        }

        public async Task<int> GetLoggedInSupervisorsCount(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var query = @"SELECT COUNT(*) FROM BvSupervisorsActive WITH(NOLOCK) ";
    
            return await connection.QuerySingleAsync<int>(query); 
        }
        
        public async Task<IReadOnlyCollection<AsyncOperationCounts>> GetAsyncOperationsCount(int companyId, int executionPeriodSeconds)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var query = @$"SELECT {(int)AsyncOperationState.Completed} as State, Type as OperationType, COUNT(*) as [Count]
                          FROM [BvAsyncOperationQueue]
                          WHERE State >= {(int)AsyncOperationState.Completed} 
                            AND FinishedDate > DATEADD(second, -{executionPeriodSeconds}, GETUTCDATE())
                          GROUP BY Type
                        UNION ALL
                          SELECT State as State, Type as OperationType, COUNT(*) as [Count]
                          FROM [BvAsyncOperationQueue]
                          WHERE State IN({(int)AsyncOperationState.Queued}, {(int)AsyncOperationState.Executing})
                          GROUP BY State, Type";

            return (await connection.QueryAsync<AsyncOperationCounts>(query)).ToList();
        }
    }
}
