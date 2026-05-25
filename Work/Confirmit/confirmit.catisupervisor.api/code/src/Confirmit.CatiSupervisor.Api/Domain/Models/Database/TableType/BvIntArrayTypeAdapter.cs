using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;

public class BvIntArrayTypeEntity
{
    public int Value { get; set; }
}

public static class BvIntArrayTypeAdapter
{
    public static SqlMapper.ICustomQueryParameter CreateQueryParameter(IEnumerable<int> values)
    {
        return CreateTable(values).AsTableValuedParameter("BvIntArrayType");
    }
    
    public static SqlParameter CreateSqlParameter(string parameterName, IEnumerable<int> values)
    {
        var entities = values.Select(x => new BvIntArrayTypeEntity { Value = x });

        var table = CreateTable(entities);

        return new SqlParameter(parameterName, table)
        {
            TypeName = "BvIntArrayType",
            SqlDbType = SqlDbType.Structured
        };
    }
    
    private static DataTable CreateTable(IEnumerable<BvIntArrayTypeEntity> entities)
    {
        var table = CreateTable();

        foreach(var entity in entities)
            Add(table, entity.Value);

        return table;
    }
    
    private static DataTable CreateTable(IEnumerable<int> values)
    {
        var table = CreateTable();

        foreach(var value in values)
            Add(table, value);

        return table;
    }
    
    private static DataTable CreateTable()
    {
        var table = new DataTable();
            
        table.Columns.Add("Value", typeof (int));

        return table;
    }

    private static void Add(DataTable table, int value)
    {
        var row = table.NewRow();

        row.ItemArray = new object[]
        {
            value
        };

        table.Rows.Add(row);
    }
}