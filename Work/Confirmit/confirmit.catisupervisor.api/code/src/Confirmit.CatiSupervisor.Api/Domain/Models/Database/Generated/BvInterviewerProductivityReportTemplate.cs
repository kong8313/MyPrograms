using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInterviewerProductivityReportTemplate
{
    public int Id { get; set; }

    public string Name { get; set; }

    public DateTime DateCreated { get; set; }

    public string CreatorName { get; set; }

    public string CreatorLogin { get; set; }

    public DateTime LastModified { get; set; }

    public byte AccessType { get; set; }

    public bool IsPortrait { get; set; }

    public bool IsDefault { get; set; }

    public bool IncludeZeroValues { get; set; }

    public bool ShowDialerAttempts { get; set; }

    public bool IncludeBreakTimeInCalculations { get; set; }

    public bool SplitBySurvey { get; set; }

    public int TimeRepresentationType { get; set; }

    public string ColumnData { get; set; }
}
