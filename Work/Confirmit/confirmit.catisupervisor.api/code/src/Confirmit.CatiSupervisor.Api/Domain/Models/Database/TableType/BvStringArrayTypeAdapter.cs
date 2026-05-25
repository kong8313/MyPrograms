using System.Data;
using System.Collections.Generic;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;

public static class BvStringArrayTypeAdapter
{
    public static SqlMapper.ICustomQueryParameter CreateQueryParameter(IEnumerable<string> values)
    {
        return CreateTable(values).AsTableValuedParameter("BvStringArrayType");
    }
    
    private static DataTable CreateTable(IEnumerable<string> values)
    {
        var table = CreateTable();

        foreach(var value in values)
            Add(table, value);

        return table;
    }
    
    private static DataTable CreateTable()
    {
        var table = new DataTable();
            
        table.Columns.Add("Value", typeof (string));

        return table;
    }

    private static void Add(DataTable table, string value)
    {
        var row = table.NewRow();

        row.ItemArray = new object[]
        {
            value
        };

        table.Rows.Add(row);
    }
}