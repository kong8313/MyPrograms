using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvExternalTransferTelephoneNumber
{
    public int Id { get; set; }

    public string TelephoneNumber { get; set; }

    public string Description { get; set; }

    public bool Hidden { get; set; }
}
