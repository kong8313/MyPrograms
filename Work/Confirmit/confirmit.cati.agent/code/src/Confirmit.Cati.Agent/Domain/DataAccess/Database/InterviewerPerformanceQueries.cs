using System;
using System.Data;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class InterviewerPerformanceQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public InterviewerPerformanceQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task Aggregate(int companyId, DateTime startDateTime, string completedItses)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using var transaction = await connection.BeginTransactionAsync();

            var procedure = "BvSpAggregateInterviewerPerformance";
            var parameters = new { StartDateTime = startDateTime, CompletedItses = completedItses };
            await connection.QueryAsync(procedure, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);

            await transaction.CommitAsync();
        }
    }
}
