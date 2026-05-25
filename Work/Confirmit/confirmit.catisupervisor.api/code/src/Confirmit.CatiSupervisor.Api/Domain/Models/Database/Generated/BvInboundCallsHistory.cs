using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInboundCallsHistory
{
    public int Id { get; set; }

    public DateTime FiredTime { get; set; }

    public string InboundTelNumber { get; set; }

    public string RespondentTelNumber { get; set; }

    public int? SurveyId { get; set; }

    public int? InterviewId { get; set; }

    public int OperationType { get; set; }

    public string InboundCallId { get; set; }
}
