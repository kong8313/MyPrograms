using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAppointmentsAlertStatus
{
    public int Id { get; set; }

    public int SurveySid { get; set; }

    public string SurveyName { get; set; }

    public string ProjectId { get; set; }

    public int InterviewId { get; set; }

    public DateTime AppointmentTime { get; set; }

    public int? Tzid { get; set; }

    public string Resource { get; set; }

    public string Contact { get; set; }

    public int AlertStatus { get; set; }

    public int CallId { get; set; }

    public int ExtendedStatus { get; set; }
}
