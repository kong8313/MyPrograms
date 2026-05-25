using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvActiveDial
{
    public long Id { get; set; }

    public byte Type { get; set; }

    public int DialerId { get; set; }

    public string DialerTelephoneNumber { get; set; }

    public string RespondentTelephoneNumber { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? AnswerTime { get; set; }

    public string InboundCallId { get; set; }

    public string TransferId { get; set; }

    public int InitialSurveyId { get; set; }

    public byte State { get; set; }

    public int SurveyId { get; set; }

    public long CampaignId { get; set; }

    public int InterviewId { get; set; }

    public int CallId { get; set; }

    public int MainPersonId { get; set; }

    public string JsonTransferState { get; set; }

    public byte? TransferType { get; set; }

    public string JsonCallOutcomeMetadata { get; set; }

    public int? RingTime { get; set; }

    public string DialerCallerId { get; set; }

    public int? DialerCallOutcome { get; set; }
}
