using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvBreakType
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public bool IsPaid { get; set; }

    public int? YellowThreshold { get; set; }

    public int? RedThreshold { get; set; }
}
