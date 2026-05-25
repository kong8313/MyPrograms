using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonOrGroupAssignmentOnSurvey
{
    public int Id { get; set; }

    public int CallCenterId { get; set; }

    public int PersonOrGroupId { get; set; }

    public int SurveyId { get; set; }
}
