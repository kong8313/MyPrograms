using System;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.Models;

public class SurveyConnectionInfo : IDisposable 
{
    public string SchemaName { get; }
    public SqlConnection Connection { get; }

    public SurveyConnectionInfo(SqlConnection connection, string schemaName = "dbo")
    {
        Connection = connection;
        SchemaName = schemaName;
    }

    public void Dispose()
    {
        Connection.Dispose();
    }
}