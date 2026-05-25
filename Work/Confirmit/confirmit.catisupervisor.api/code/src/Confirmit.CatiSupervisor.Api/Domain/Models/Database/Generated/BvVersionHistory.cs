using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvVersionHistory
{
    public int Id { get; set; }

    public int Major { get; set; }

    public int Minor { get; set; }

    public string BranchName { get; set; }

    public int ScriptNumber { get; set; }

    /// <summary>
    /// The description from ScriptDefinitionFile
    /// </summary>
    public string Description { get; set; }

    public DateTime ScriptAppliedDate { get; set; }

    /// <summary>
    /// Time in milliseconds took to apply the script
    /// </summary>
    public int Duration { get; set; }

    public string ScriptText { get; set; }

    public string ScriptOutput { get; set; }

    public bool IsAppliedDuringDbcreation { get; set; }

    public string DbUpateUtilityVersion { get; set; }

    public string ActiveUser { get; set; }
}
