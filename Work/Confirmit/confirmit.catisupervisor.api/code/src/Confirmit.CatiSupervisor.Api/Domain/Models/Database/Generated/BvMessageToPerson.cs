using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvMessageToPerson
{
    public int MessageId { get; set; }

    public int InterviewerId { get; set; }

    public bool? IsSeen { get; set; }

    public virtual BvPerson Interviewer { get; set; }

    public virtual BvMessages Message { get; set; }
}
