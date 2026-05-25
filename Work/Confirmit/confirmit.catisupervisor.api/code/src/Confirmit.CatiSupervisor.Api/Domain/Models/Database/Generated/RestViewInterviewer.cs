using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class RestViewInterviewer
{
    public int InterviewerId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int ManualSelection { get; set; }

    public bool? HasNewMessage { get; set; }

    public string AutomaticSurveyId { get; set; }

    public int? AllowedChoices { get; set; }

    public bool IsLocked { get; set; }

    public DateTimeOffset? LockedDate { get; set; }

    public int AssignmentsListMode { get; set; }

    public int? CallGroupId { get; set; }

    public int CallCenterId { get; set; }

    public string Location { get; set; }

    public DateTimeOffset? PwdSetDate { get; set; }

    public byte DialTypeId { get; set; }
}
