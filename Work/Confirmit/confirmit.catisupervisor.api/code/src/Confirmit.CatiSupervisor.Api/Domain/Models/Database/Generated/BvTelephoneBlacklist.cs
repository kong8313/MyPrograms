using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTelephoneBlacklist
{
    public int Id { get; set; }

    public string TelephoneNumber { get; set; }

    public byte Type { get; set; }

    public DateTime Timestamp { get; set; }

    public string Comment { get; set; }
}
