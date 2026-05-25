using System.Runtime.Serialization;

namespace Confirmit.Cati.Agent.Domain.Models;

/// <summary>
/// Database table column details for data replication.
/// </summary>
[DataContract(Namespace = "http://www.confirmit.com/ManagementService/18/08/2009/ReplicationColumnInfo")]
public class ReplicationColumnInfo : ColumnInfo
{
    /// <summary>
    /// Column ID.
    /// Use TSQL method 
    /// <code>
    /// COLUMNPROPERTY(object_id('&lt;table name>'), '&lt;column name>', 'ColumnId')
    /// </code>
    /// to get Column ID.
    /// See http://msdn.microsoft.com/en-us/library/ms174968.aspx for details.
    /// </summary>
    [DataMember]
    public int Id { get; set; }

    /// <summary>
    /// An array of identifiers of quotas, which belongs to the variable.
    /// </summary>
    [DataMember]
    public int[] QuotaIds { get; set; }
}