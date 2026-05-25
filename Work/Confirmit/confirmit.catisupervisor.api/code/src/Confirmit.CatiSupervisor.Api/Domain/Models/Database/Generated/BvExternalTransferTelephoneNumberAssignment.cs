using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvExternalTransferTelephoneNumberAssignment
{
    public int ExternalTransferTelephoneNumberId { get; set; }

    public int SurveyId { get; set; }

    public virtual BvExternalTransferTelephoneNumber ExternalTransferTelephoneNumber { get; set; }

    public virtual BvSurvey Survey { get; set; }
}
