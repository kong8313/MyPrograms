using System.Collections.Generic;
using System.Data;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;

public static class BvInterviewTypeOrderedAdapter
{
    public static DataTable CreateTable(IEnumerable<BvInterviewTypeOrderedEntity> entities)
    {
        var table = CreateTable();

        foreach(var entity in entities)
            Add(table, entity);

        return table;
    }
    
    private static DataTable CreateTable()
    {
        var table = new DataTable();
            
        table.Columns.Add("OrderId", typeof (int));
            
        table.Columns.Add("SurveySid", typeof (int));
            
        table.Columns.Add("IID", typeof (int));

        return table;
    }

    private static void Add(DataTable table, BvInterviewTypeOrderedEntity entity)
    {
        var row = table.NewRow();

        row.ItemArray = new object[]
        {
            entity.OrderId,
            entity.SurveySid,
            entity.IID,
        };

        table.Rows.Add(row);
    }
}