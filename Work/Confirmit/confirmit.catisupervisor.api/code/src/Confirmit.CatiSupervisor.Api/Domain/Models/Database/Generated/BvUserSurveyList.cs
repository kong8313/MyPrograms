using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvUserSurveyList
{
    public string UserName { get; set; }

    public byte ListType { get; set; }

    public int SurveyId { get; set; }

    public DateTime AddedTime { get; set; }
}
