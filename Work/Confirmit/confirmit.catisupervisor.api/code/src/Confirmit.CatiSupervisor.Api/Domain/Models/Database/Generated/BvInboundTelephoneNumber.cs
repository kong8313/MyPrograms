using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInboundTelephoneNumber
{
    public string TelephoneNumber { get; set; }

    public int DialerId { get; set; }

    public int? SurveyId { get; set; }

    public string AudioMessagesJson { get; set; }

    public virtual BvSurvey Survey { get; set; }
}
