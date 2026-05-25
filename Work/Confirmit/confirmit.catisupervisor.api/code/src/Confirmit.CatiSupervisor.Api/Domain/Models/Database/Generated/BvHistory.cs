using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvHistory
{
    public int Id { get; set; }

    public int SurveyId { get; set; }

    public string TelephoneNumber { get; set; }

    public DateTime FiredTime { get; set; }

    public int? InterviewId { get; set; }

    public short? Its { get; set; }

    public int? AppointmentId { get; set; }

    public int? WaitingTime { get; set; }

    public int? ConfirmitDuration { get; set; }

    public int? Duration { get; set; }

    public int? BatchId { get; set; }

    public int? PersonSid { get; set; }

    public byte? RoleId { get; set; }

    public int CallCenterId { get; set; }

    public int? OpenEndReviewDuration { get; set; }

    public int? LinkedInterviewSessionId { get; set; }

    public int? DisplayTime { get; set; }

    public int? PreviewTime { get; set; }

    public int? ConnectedTime { get; set; }

    public int? WrapTime { get; set; }

    public byte? DialTypeId { get; set; }

    public int? CallAttemptNumber { get; set; }

    public int? SessionId { get; set; }
}
