using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaMatcherBuilder
{
    private readonly QuotaDatabaseReader _quotaDatabaseReader;
    private readonly QuotasQueries _quotasQueries;
    private readonly QuotaCellsQueries _quotaCellsQueries;

    public QuotaMatcherBuilder(
        QuotaDatabaseReader quotaDatabaseReader,
        QuotasQueries quotasQueries, 
        QuotaCellsQueries quotaCellsQueries)
    {
        _quotaDatabaseReader = quotaDatabaseReader;
        _quotasQueries = quotasQueries;
        _quotaCellsQueries = quotaCellsQueries;
    }
    
    public async Task<QuotaMatcher> Build(
        int surveyId, int quotaId, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var quotaMatcher = new QuotaMatcher();

        var quota = await _quotasQueries.TryGetQuotaById(surveyId, quotaId, openedConnection, transaction);
        if (quota?.IsFcd == 1)
        {
            await AddQuota(quotaMatcher, surveyId, quotaId, openedConnection, transaction);
        }

        return quotaMatcher;
    }

    private async Task AddQuota(
        QuotaMatcher quotaMatcher, int surveyId, int quotaId, 
        SqlConnection openedConnection, SqlTransaction transaction)
    {
        var fields = await _quotaDatabaseReader.GetQuotaFields(
            surveyId, quotaId, openedConnection, transaction);
        var quotaCells = await _quotaCellsQueries.GetCells(
            surveyId, quotaId, openedConnection, transaction);
        var availableValues = await _quotaDatabaseReader.GetFieldPrecodes(
            surveyId, quotaId, openedConnection, transaction);

        quotaMatcher.AddQuota(fields.ToList(), quotaCells, availableValues);
    }
}