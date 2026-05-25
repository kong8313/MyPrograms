using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSupervisorsActive
{
    public string UserName { get; set; }

    public DateTime LastActiveTime { get; set; }

    public int Connections { get; set; }

    public int CallCenterId { get; set; }
}
