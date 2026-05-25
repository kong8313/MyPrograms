using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public static class ReplicationSchemaService
{
    /// <summary>
    /// Format string for the name of the table with the replicated data. Use 
    /// <see cref="GetDestinationTableName"/> method to get table name by survey SID.
    /// </summary>
    private const string ReplicatedDataTableNameFormat = "BvReplicatedData_{0}";
    public static string GetDestinationTableName(int surveySid)
    {
        return String.Format(ReplicatedDataTableNameFormat, surveySid);
    }
}