using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvFilterFields
{
    public int Id { get; set; }

    public int FilterSid { get; set; }

    public int Table { get; set; }

    public string Column { get; set; }

    public int Type { get; set; }

    public int Sign { get; set; }

    public string Value { get; set; }

    public bool IsNeedCast { get; set; }
}
