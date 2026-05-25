using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAlerts
{
    public int Id { get; set; }

    public string Type { get; set; }

    public DateTime TriggerTime { get; set; }

    public int CallCenterId { get; set; }
}
