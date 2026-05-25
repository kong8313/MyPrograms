using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class InterviewQuotaCellService
{
    private const int BatchSize = 10000;

    private readonly InterviewQuotaCellQuery _interviewQuotaCellRepository;
    private readonly QuotaMatcherBuilder _quotaMatcherBuilder;
    private readonly ReplicatedDataQueries _replicatedDataQueries;

    public InterviewQuotaCellService(
        InterviewQuotaCellQuery interviewQuotaCellRepository,
       QuotaMatcherBuilder quotaMatcherBuilder,
       ReplicatedDataQueries replicatedDataQueries)
    {
        _interviewQuotaCellRepository = interviewQuotaCellRepository;
        _quotaMatcherBuilder = quotaMatcherBuilder;
        _replicatedDataQueries = replicatedDataQueries;
    }

    private async Task PopulateBatch(
        QuotaMatcher quotaMatcher, DataTable interviewsData, SqlConnection connection, SqlTransaction transaction)
    {
        var newEntities = new List<BvInterviewQuotaCell>();

        foreach (var interview in interviewsData.Rows)
        {
            var interviewQuotaCells = quotaMatcher.GetInterviewQuotaCells((DataRow)interview);
            newEntities.AddRange(interviewQuotaCells);
        }

        await _interviewQuotaCellRepository.Insert(newEntities, connection, transaction);
    }

    public async Task Populate(int companyId, int surveyId, int quotaId, SqlConnection connection, SqlTransaction transaction)
    {
        var quotaMatcher = await _quotaMatcherBuilder.Build(surveyId, quotaId, connection, transaction);

        await Populate(companyId, surveyId, quotaMatcher, connection, transaction);
    }

    private async Task Populate(int companyId, int surveyId, QuotaMatcher quotaMatcher, SqlConnection connection, SqlTransaction transaction)
    {
        var (reader, connectionForReader) = await _replicatedDataQueries.ExecuteReplicatedDataReader(companyId, surveyId);
        await using (connectionForReader)
        using (reader)
        {
            var batch = ReadBatch(reader, BatchSize);
            while (batch.Rows.Count > 0)
            {
                await PopulateBatch(quotaMatcher, batch, connection, transaction);

                batch = ReadBatch(reader, BatchSize);
            }
        }
    }
    
    private static DataTable ReadBatch(IDataReader reader, int batchSize)
    {
        var dt = new DataTable();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
        }

        for (int rowsReader = 0; rowsReader < batchSize && reader.Read(); rowsReader++)
        {
            var row = dt.NewRow();
            for (int i = 0; i < reader.FieldCount; i++)
                row[i] = reader[i];

            dt.Rows.Add(row);
        }
        
        return dt;
    }
}