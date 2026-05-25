using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvCallHistory
{
    public long Id { get; set; }

    public DateTime FiredTime { get; set; }

    public int? ApptId { get; set; }

    public int? ShiftTypeId { get; set; }

    public int InterviewId { get; set; }

    public int SurveyId { get; set; }

    public short? Its { get; set; }

    public byte? DialingMode { get; set; }

    public short? CallState { get; set; }

    public int? Priority { get; set; }

    public DateTime? TimeInShift { get; set; }

    public DateTime? ExpireTime { get; set; }

    public int? ExplicitSid { get; set; }

    public byte? ExplicitType { get; set; }

    public int? CellId { get; set; }

    public int OperationId { get; set; }

    public byte OperationType { get; set; }

    public int CallCenterId { get; set; }

    public bool BlockedByFcd { get; set; }

    public byte? DialTypeId { get; set; }
}
