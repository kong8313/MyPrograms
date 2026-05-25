using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyDialer
{
    public int SurveyId { get; set; }

    public byte DialTypeId { get; set; }

    public int? DialerId { get; set; }
}
