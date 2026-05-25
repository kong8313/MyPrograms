using System.Runtime.Serialization;

namespace Confirmit.Cati.Agent.Domain.Models;

/// <summary>
/// Database table details for data replication.
/// </summary>
[DataContract(Namespace = "http://www.confirmit.com/ManagementService/18/08/2009/TableInfo")]
public class TableInfo
{
    /// <summary>
    /// Simple table name without any prefixes and square brackets.
    /// </summary>
    [DataMember]
    public string Name { get; set; }

    /// <summary>
    /// Array of table columns used for replication.
    /// </summary>
    [DataMember]
    public ReplicationColumnInfo[] ReplicationColumns { get; set; }

    /// <summary>
    /// Array of primary key columns of the table.
    /// </summary>
    [DataMember]
    public ColumnInfo[] PrimaryKeyColumns { get; set; }
}