using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

public class CallManagementInterview
{
    public CallManagementInterviewsListItem Interview { get; set; }
    public DateTimeOffset CurrentTimeInRespondentTimezone { get; set; }
}