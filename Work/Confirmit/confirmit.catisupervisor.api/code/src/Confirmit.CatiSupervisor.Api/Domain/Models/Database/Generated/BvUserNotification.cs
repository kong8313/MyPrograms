using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvUserNotification
{
    public int Id { get; set; }

    public int Type { get; set; }

    public int ObjectId { get; set; }

    public DateTime SendDate { get; set; }

    public string Subject { get; set; }

    public string Body { get; set; }
}
