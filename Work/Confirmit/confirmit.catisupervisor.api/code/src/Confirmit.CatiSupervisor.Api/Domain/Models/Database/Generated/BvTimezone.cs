using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTimezone
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Bias { get; set; }

    public int DaylightType { get; set; }

    public string StandardName { get; set; }

    public DateTime? StandardStart { get; set; }

    public int? StandardDayOfWeek { get; set; }

    public int StandardBias { get; set; }

    public string DaylightName { get; set; }

    public DateTime? DaylightStart { get; set; }

    public int? DaylightDayOfWeek { get; set; }

    public int DaylightBias { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<BvTimezoneShift> BvTimezoneShift { get; set; } = new List<BvTimezoneShift>();
}
