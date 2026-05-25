using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvDialHistory
{
    public int Id { get; set; }

    public byte Type { get; set; }

    public int DialerId { get; set; }

    public int InitialSurveyId { get; set; }

    public string DialerTelephoneNumber { get; set; }

    public string RespondentTelephoneNumber { get; set; }

    public string InboundCallId { get; set; }

    public byte CallCompleteStatus { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? AnswerTime { get; set; }

    public DateTime FinishTime { get; set; }

    public string JsonCallOutcomeMetadata { get; set; }

    public int? RingTime { get; set; }

    public string DialerCallerId { get; set; }

    public int? DialerCallOutcome { get; set; }
}
