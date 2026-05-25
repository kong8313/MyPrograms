using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class InterviewQuotaCellQuery
{
    private readonly BulkCopy _bulkCopy;
        
    public InterviewQuotaCellQuery(BulkCopy bulkCopy)
    {
        _bulkCopy = bulkCopy;
    }
    
    public async Task Insert(List<BvInterviewQuotaCell> cells, SqlConnection connection, SqlTransaction transaction)
    {
        var bulkTable = CreateDataTable();
        foreach (var cell in cells)
        {
            SaveEntity2DataTable(bulkTable, cell);
        }
        
        await _bulkCopy.Copy(connection, bulkTable, transaction);
    }
    
    private DataTable CreateDataTable()
    {
        var table = new DataTable("BvInterviewQuotaCell");
        var columnSurveyID = new DataColumn("SurveyID", typeof(int));
        columnSurveyID.AllowDBNull = false;
        table.Columns.Add(columnSurveyID);

        var columnInterviewId = new DataColumn("InterviewId", typeof(int));
        columnInterviewId.AllowDBNull = false;
        table.Columns.Add(columnInterviewId);

        var columnQuotaID = new DataColumn("QuotaID", typeof(int));
        columnQuotaID.AllowDBNull = false;
        table.Columns.Add(columnQuotaID);

        var columnCellID = new DataColumn("CellID", typeof(int));
        columnCellID.AllowDBNull = false;
        table.Columns.Add(columnCellID);

        return table;
    }

    private void SaveEntity2DataTable(DataTable table, BvInterviewQuotaCell entity)
    {
        var rowData = new object[]
        {
            entity.SurveyId,
            entity.InterviewId,
            entity.QuotaId,
            entity.CellId
        };

        table.Rows.Add(rowData);
    }
}