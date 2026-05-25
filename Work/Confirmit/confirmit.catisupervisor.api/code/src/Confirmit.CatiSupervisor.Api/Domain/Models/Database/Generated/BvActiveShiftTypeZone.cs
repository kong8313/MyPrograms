using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvActiveShiftTypeZone
{
    public int Id { get; set; }

    public int SurveyId { get; set; }

    public byte ShiftPriority { get; set; }
}
