using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

public class FiltersListItem
{
    public string Name { get; set; }
    public int Id { get; set; }
    public bool IsApplicable { get; set; }
    public string IncompatibilityReason { get; set; }
    public List<string> NotApplicableFields { get; set; }
}
