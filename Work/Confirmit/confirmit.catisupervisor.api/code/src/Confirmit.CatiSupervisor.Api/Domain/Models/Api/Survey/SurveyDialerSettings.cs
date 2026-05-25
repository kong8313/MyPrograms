using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

public class SurveyDialerSettings
{
    public DialerParameter[] DialerParameters { get; set; }
    public string[] InboundDDINumbers { get; set; }
    public InboundSurveyBehavior InboundSurveyBehavior { get; set; }
    public InternalTransferType InternalTransferType { get; set; }
    public ExternalTransferType ExternalTransferType { get; set; }
}

public class PatchSurveyDialerSettings
{
    public PatchDialerParameter[] DialerParameters { get; set; }
    public InboundSurveyBehavior? InboundSurveyBehavior { get; set; }
    public InternalTransferType? InternalTransferType { get; set; }
    public ExternalTransferType? ExternalTransferType { get; set; }
}
public class DialerParameter
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public string Description { get; set; }
}

public class PatchDialerParameter
{
    public string Id { get; set; }
    public string Value { get; set; }
}