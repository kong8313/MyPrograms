using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

public class SearchableFieldForSelection
{
    public string Name { get; set; }
    public bool IsSelected { get; set; }
    public bool IsSystem { get; set; }
    public string Type { get; set; }
    public bool IsNumeric { get; set; }
    [JsonIgnore] 
    public string SystemName { get; set; }
    
    [JsonIgnore] 
    public int ColumnId { get; set; }
    
    [JsonIgnore] 
    public int TableId { get; set; }
}

public class InterviewerSearchableFieldForSelection
{
    public string Name { get; set; }
    public bool IsSelected { get; set; }
    public bool IsSystem { get; set; }
    public string Type { get; set; }
    public int OrderNumber { get; set; }
}

public class SearchableFieldForSelectionUpdateModel
{
    public string Name { get; set; }
    public bool IsSelected { get; set; }
}

public class InterviewerSearchableFieldForSelectionUpdateModel : SearchableFieldForSelectionUpdateModel
{
    public int OrderNumber { get; set; }
}
public class SelectedSearchableField
{
    public string Name { get; set; }
    public bool IsSystem { get; set; }
    public int Type { get; set; }
}