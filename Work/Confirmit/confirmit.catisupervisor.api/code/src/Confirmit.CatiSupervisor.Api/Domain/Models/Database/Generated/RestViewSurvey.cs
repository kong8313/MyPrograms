using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class RestViewSurvey
{
    public string SurveyId { get; set; }

    public string SurveyName { get; set; }

    public int SampleSize { get; set; }

    public int State { get; set; }
}
