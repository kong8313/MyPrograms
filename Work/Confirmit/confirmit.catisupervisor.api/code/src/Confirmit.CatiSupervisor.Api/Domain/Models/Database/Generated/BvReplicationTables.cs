using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvReplicationTables
{
    public int Id { get; set; }

    public int SurveySid { get; set; }

    public string TableName { get; set; }

    public long? LastVersion { get; set; }

    public string PrimaryKey { get; set; }
}
