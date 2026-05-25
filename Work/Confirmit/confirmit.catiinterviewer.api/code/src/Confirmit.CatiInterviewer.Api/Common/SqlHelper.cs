using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.Common;

public static class SqlHelpers
{
    public static async Task<bool> ColumnExistsAsync(IDbConnection connection, string schema, string tableName, string columnName)
    {
        if (connection == null) throw new ArgumentNullException(nameof(connection));

        const string sql = @"
            SELECT COUNT(1)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = @Schema AND TABLE_NAME = @TableName AND COLUMN_NAME = @ColumnName;
        ";

        var count = await connection.ExecuteScalarAsync<int>(sql, new
        {
            Schema = schema,
            TableName = tableName,
            ColumnName = columnName
        });

        return count > 0;
    }
}