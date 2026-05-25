using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSchedule
{
    public int ScheduleId { get; set; }

    public string XmlInUse { get; set; }

    public string XmlUnderDev { get; set; }

    public string ScriptSource { get; set; }

    public string Name { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime ModifyDate { get; set; }

    public bool RegenerateIsRequired { get; set; }

    public int? DesignStateGroupId { get; set; }

    public bool IsSampleUpdateRuleSet { get; set; }

    public virtual ICollection<BvScheduleError> BvScheduleError { get; set; } = new List<BvScheduleError>();

    public virtual ICollection<BvSurvey> BvSurvey { get; set; } = new List<BvSurvey>();

    public virtual BvStateGroup DesignStateGroup { get; set; }
}
