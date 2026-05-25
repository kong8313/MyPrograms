using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

public class CallProperties
{
    public DateTime? TimeToCall { get; set; }
    public DateTime? TimeToExpire { get; set; }
    public int? CallState { get; set; }
    public int? CallPriority { get; set; }
    public int? ShiftType { get; set; }
    public int? ExtendedStatus { get; set; }
    public byte? DialingMode { get; set; }
}