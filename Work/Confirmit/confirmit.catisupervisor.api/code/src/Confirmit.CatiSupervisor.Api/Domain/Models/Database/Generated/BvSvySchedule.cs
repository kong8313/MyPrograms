using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSvySchedule
{
    public int Id { get; set; }

    public int ApptId { get; set; }

    public int ShiftTypeId { get; set; }

    public int? InterviewId { get; set; }

    public int SurveySid { get; set; }

    public int CallState { get; set; }

    public int Priority { get; set; }

    public DateTime? TimeInShift { get; set; }

    public DateTime ExpireTime { get; set; }

    public int ExplicitSid { get; set; }

    public int ExplicitType { get; set; }

    public Guid RuleNumber { get; set; }

    public int CallOrder { get; set; }

    public int OldPriority { get; set; }

    public int ConditionValue { get; set; }

    public int CellId { get; set; }

    public byte DialTypeId { get; set; }

    public byte Type { get; set; }

    public int DialerId { get; set; }

    public long ActiveDialId { get; set; }
}
