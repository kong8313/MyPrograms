using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;

public class QuotaBalancingQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public QuotaBalancingQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<List<BvQuotaBalancing>> GetBalancedQuotas(int companyId, int surveyId)
    {
        var sql = "SELECT * FROM BvQuotaBalancing WHERE SurveyID = @SurveyId";

        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var balancedQuotas = await conn.QueryAsync<BvQuotaBalancing>(sql, new { SurveyId = surveyId });
            return balancedQuotas.ToList();
        }
    }

    public async Task<string[]> GetBalancedFields(int companyId, int surveyId)
    {
        var sql = "SELECT FieldName FROM BvQuotaFilter WHERE SurveyID = @SurveyId";

        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var balancedFields = await conn.QueryAsync<string>(sql, new { SurveyId = surveyId });
            return balancedFields.ToArray();
        }
    }

    public async Task SetBalancedQuotasForSurvey(int companyId, int surveyId, IReadOnlyCollection<BvQuotaBalancing> quotas, IReadOnlyCollection<BvQuotaFilter> filters)
    {
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                string sqlBalancing = "DELETE FROM BvQuotaBalancing WHERE SurveyID = @SurveyId";
                await conn.ExecuteAsync(sqlBalancing, new { SurveyId = surveyId });

                string sqlFilter = "DELETE FROM BvQuotaFilter WHERE SurveyID = @SurveyId";
                await conn.ExecuteAsync(sqlFilter, new { SurveyId = surveyId });

                foreach (var quota in quotas ?? new BvQuotaBalancing[] { })
                {
                    string sqlInsertBalancing =
                        @"
                    INSERT INTO BvQuotaBalancing 
                    (SurveyId, QuotaId, QuotaName, Priority, PromotionThreshold, PromotionCoefficient) 
                    VALUES (@SurveyId, @QuotaId, @QuotaName, @Priority, @PromotionThreshold, @PromotionCoefficient)";

                    await conn.ExecuteAsync(sqlInsertBalancing, quota);
                }

                foreach (var filter in filters ?? new BvQuotaFilter[] { })
                {
                    string sqlInsertFilter =
                        @"
                    INSERT INTO BvQuotaFilter 
                    (SurveyId, FieldName) 
                    VALUES (@SurveyId, @FieldName)";

                    await conn.ExecuteAsync(sqlInsertFilter, filter);
                }

                transaction.Complete();
            }
        }
    }
}