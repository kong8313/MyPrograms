using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSystemSettings
{
    public string SystemName { get; set; }

    public string DisplayName { get; set; }

    public string Group { get; set; }

    public string Description { get; set; }

    public int Type { get; set; }

    public bool Hidden { get; set; }

    public string Value { get; set; }
}
