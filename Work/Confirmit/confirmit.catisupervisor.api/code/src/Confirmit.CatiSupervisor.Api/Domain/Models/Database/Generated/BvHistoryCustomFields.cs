using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvHistoryCustomFields
{
    public int Id { get; set; }

    public int SourceTable { get; set; }

    public string SourceFieldName { get; set; }

    public string DisplayName { get; set; }

    public string Description { get; set; }

    public bool IsActive { get; set; }
}
