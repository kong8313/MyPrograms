using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class ReplicatedDataQueries
{
    private const string ReplicatedDataTableNameFormat = "BvReplicatedData_{0}";
    
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly QuotaDatabaseReader _quotaDatabaseReader;

    public ReplicatedDataQueries( ISqlConnectionProvider sqlConnectionProvider, QuotaDatabaseReader quotaDatabaseReader)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
        _quotaDatabaseReader = quotaDatabaseReader;
    }

    private string GetDestinationTableName(int surveyId)
    {
        return String.Format(ReplicatedDataTableNameFormat, surveyId);
    }

    public async Task<(IDataReader, SqlConnection)> ExecuteReplicatedDataReader(int companyId, int surveyId)
    {
        var tableName = GetDestinationTableName(surveyId);
        
        var query = $"SELECT {await GetFieldsToFetch(companyId, surveyId)} FROM {tableName}";
        
        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return (await connection.ExecuteReaderAsync(query), connection);
    }

    private async Task<string> GetFieldsToFetch(int companyId, int surveyId)
    {
        var fields = (await _quotaDatabaseReader.GetAllFields(companyId, surveyId)).ToList();
        fields.Add("respid");
        return String.Join(", ", fields.Select(x => $"[{x}]"));
    }
}