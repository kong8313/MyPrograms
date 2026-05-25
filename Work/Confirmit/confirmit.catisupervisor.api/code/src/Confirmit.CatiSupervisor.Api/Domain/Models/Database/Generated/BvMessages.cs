using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvMessages
{
    public int Id { get; set; }

    public string Body { get; set; }

    public DateTime CreateTime { get; set; }

    public string SupervisorName { get; set; }

    public virtual ICollection<BvMessageToPerson> BvMessageToPerson { get; set; } = new List<BvMessageToPerson>();
}
