using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvUserSurveyPermission
{
    public string UserName { get; set; }

    public int SurveySid { get; set; }

    public virtual BvSurvey SurveyS { get; set; }
}
