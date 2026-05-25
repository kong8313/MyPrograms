using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvState
{
    public int StateId { get; set; }

    public string Name { get; set; }

    public int Priority { get; set; }

    public int StateGroupId { get; set; }

    public int Da { get; set; }

    public bool FcdAction { get; set; }

    public string AaporCode { get; set; }
}
