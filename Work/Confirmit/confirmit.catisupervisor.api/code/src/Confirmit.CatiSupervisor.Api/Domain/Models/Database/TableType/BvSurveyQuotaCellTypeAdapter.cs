using System.Collections.Generic;
using System.Data;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;

public static class BvSurveyQuotaCellTypeAdapter
{
    public static SqlMapper.ICustomQueryParameter CreateQueryParameter(IEnumerable<BvSurveyQuotaCell> entities)
    {
        return CreateTable(entities).AsTableValuedParameter("BvSurveyQuotaCellType");
    }

    private static DataTable CreateTable(IEnumerable<BvSurveyQuotaCell> entities)
    {
        var table = CreateTable();

        foreach(var entity in entities)
            Add(table, entity);

        return table;
    }
    
    private static DataTable CreateTable()
    {
        var table = new DataTable();
        
        table.Columns.Add("SurveyID", typeof (int));
        
        table.Columns.Add("QuotaID", typeof (int));
        
        table.Columns.Add("CellID", typeof (int));
        
        table.Columns.Add("Counter", typeof (int));
        
        table.Columns.Add("Limit", typeof (int));
        
        table.Columns.Add("LiveCounter", typeof (int));
        
        table.Columns.Add("LiveLimit", typeof (int));
        
        table.Columns.Add("IsDisabled", typeof (bool));
        
        table.Columns.Add("IsOpen", typeof (bool));
        
        table.Columns.Add("XmlData", typeof (string));

        return table;
    }

    private static void Add(DataTable table, BvSurveyQuotaCell entity)
    {
        var row = table.NewRow();

        row.ItemArray = new object[]
        {
            entity.SurveyId,
            entity.QuotaId,
            entity.CellId,
            entity.Counter,
            entity.Limit,
            entity.LiveCounter,
            entity.LiveLimit,
            entity.IsDisabled,
            entity.IsOpen,
            entity.XmlData,
        };

        table.Rows.Add(row);
    }
}