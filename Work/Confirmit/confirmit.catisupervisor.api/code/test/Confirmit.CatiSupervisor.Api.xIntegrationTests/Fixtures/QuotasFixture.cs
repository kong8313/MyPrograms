using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class QuotasFixture : ServicesFixture
    {
        public async Task ChangeQuotaCellsStates(
            int companyId,
            string projectId, 
            int quotaId, 
            int[] optimisticallyOpenedCellsIds = null, 
            int[] optimisticallyClosedCellsIds = null,
            int[] pessimisticallyOpenedCellsIds = null, 
            int[] pessimisticallyClosedCellsIds = null)
        {
            var quotaCellsCountersStates = new List<QuotaCellCountersState>();
            if (optimisticallyClosedCellsIds != null)
            {
                quotaCellsCountersStates.AddRange(optimisticallyClosedCellsIds.Select(GetOptimisticallyClosedCellState));
            }
            if (optimisticallyOpenedCellsIds != null)
            {
                quotaCellsCountersStates.AddRange(optimisticallyOpenedCellsIds.Select(GetOptimisticallyOpenedCellState));
            }
            if (pessimisticallyOpenedCellsIds != null)
            {
                quotaCellsCountersStates.AddRange(pessimisticallyOpenedCellsIds.Select(GetPessimisticallyOpenedCellState));
            }
            if (pessimisticallyClosedCellsIds != null)
            {
                quotaCellsCountersStates.AddRange(pessimisticallyClosedCellsIds.Select(GetPessimisticallyClosedCellState));
            }

            var supervisorApiReadContext = await GetSupervisorApiReadContext();
            using (CreateScope(supervisorApiReadContext))
            {
                var quotaStates = new List<QuotaCellsCountersStates>
                {
                    new()
                    {
                        QuotaId = quotaId,
                        CellsCountersStates = quotaCellsCountersStates
                    }
                };

                await new SurveyQuotaCellQueries().UpdateQuotaCellsInSurveyDatabase(projectId, quotaStates);
                
                var response = await ServiceClient.UpdateQuotaCellsState(
                    companyId,
                    projectId,
                    quotaStates);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
           
            await WaitAllAsyncOperationsAreExecuted(companyId);
        }
        
        private static QuotaCellCountersState GetOptimisticallyClosedCellState(int cellId)
        {
            return new QuotaCellCountersState
            {
                CellId = cellId,
                ActualCounters = new QuotaCellCounters
                {
                    Disabled = false,
                    IsOptimistic = true,
                    Counter = 1,
                    Limit = 3,
                    LiveCounter = 5,
                    LiveLimit = 5

                },
                OldCounters = new QuotaCellCounters()
            };
        }

        private static QuotaCellCountersState GetOptimisticallyOpenedCellState(int cellId)
        {
            return new QuotaCellCountersState
            {
                CellId = cellId,
                ActualCounters = new QuotaCellCounters
                {
                    Disabled = false,
                    IsOptimistic = true,
                    Counter = 1,
                    Limit = 5,
                    LiveCounter = 5,
                    LiveLimit = 7
                },
                OldCounters = new QuotaCellCounters()
            };
        }

        private static QuotaCellCountersState GetPessimisticallyOpenedCellState(int cellId)
        {
            return new QuotaCellCountersState
            {
                CellId = cellId,
                ActualCounters = new QuotaCellCounters
                {
                    Disabled = false,
                    IsOptimistic = true,
                    Counter = 1,
                    Limit = 5,
                    LiveCounter = 1,
                    LiveLimit = 5
                },
                OldCounters = new QuotaCellCounters()
            };
        }

        private static QuotaCellCountersState GetPessimisticallyClosedCellState(int cellId)
        {
            return new QuotaCellCountersState
            {
                CellId = cellId,
                ActualCounters = new QuotaCellCounters
                {
                    Disabled = false,
                    IsOptimistic = true,
                    Counter = 3,
                    Limit = 3,
                    LiveCounter = 0,
                    LiveLimit = 5
                },
                OldCounters = new QuotaCellCounters()
            };
        }
        
        public async Task WaitAllAsyncOperationsAreExecuted(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var sql = "SELECT COUNT(*) FROM [BvAsyncOperationQueue] WHERE [State] < 2";
            int queueLength;
            int tryCnt = -1;
            do
            {
                tryCnt++;
                await Task.Delay(1000);
                queueLength = await connection.QueryFirstOrDefaultAsync<int>(sql);
            } while (queueLength > 0 && tryCnt < 10);
        }
        
        public async Task UpdateCallStates(int companyId, int surveyId, Confirmit.NetCore.Cati.TestFramework.Data.Interview[] interviews)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            foreach (var interview in interviews)
            {
                var sql =
                    @"UPDATE [BvSvySchedule] SET [CallState] = @state WHERE [SurveySID] = @surveyId AND InterviewID = @interviewId";
                await connection.QueryAsync(sql, new 
                    { state = (int)interview.Call.State , surveyId, interviewId = interview.Id });
            }
        }
        
        public async Task OpenOtherQuotas(int companyId, int surveyId, int quotaId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var sql =
                @"UPDATE [BvSurveyQuotaCell] SET [IsOPen] = 1 WHERE  [SurveyID] = @surveyId AND [QuotaID] <> @quotaId";
            await connection.QueryAsync(sql, new { surveyId, quotaId });
        }
    }
}