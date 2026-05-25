using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvReplicationColumns
{
    public int TableId { get; set; }

    public int ColumnId { get; set; }

    public string ColumnName { get; set; }

    public int ColumnType { get; set; }

    public int? ColumnMaxLength { get; set; }
}
