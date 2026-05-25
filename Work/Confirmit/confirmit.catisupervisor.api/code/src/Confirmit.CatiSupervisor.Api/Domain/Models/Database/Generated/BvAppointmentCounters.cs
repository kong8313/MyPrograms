using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAppointmentCounters
{
    public int SurveySid { get; set; }

    public string ProjectId { get; set; }

    public string SurveyName { get; set; }

    public int CountForShortInterval { get; set; }

    public int CountForLongInterval { get; set; }

    public virtual BvSurvey SurveyS { get; set; }
}
