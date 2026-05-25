using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInterview
{
    public int Id { get; set; }

    public int SurveySid { get; set; }

    public string TelephoneNumber { get; set; }

    public string RespondentName { get; set; }

    public int? TimezoneId { get; set; }

    public int TransientState { get; set; }

    public DateTime? LastCallTime { get; set; }

    public int? LastCallPersonSid { get; set; }

    public int? Duration { get; set; }

    public string ExtensionNumber { get; set; }

    public string ConfirmitSid { get; set; }

    public int BatchId { get; set; }

    public byte LastChannelId { get; set; }

    public byte DialingMode { get; set; }

    public int DialerId { get; set; }

    public bool IsSentToReview { get; set; }

    public byte DialTypeId { get; set; }

    public byte ReviewStatus { get; set; }

    public virtual ICollection<BvInterviewQuotaCell> BvInterviewQuotaCell { get; set; } = new List<BvInterviewQuotaCell>();
}
