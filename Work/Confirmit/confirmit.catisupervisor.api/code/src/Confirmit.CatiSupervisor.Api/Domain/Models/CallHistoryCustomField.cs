using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models;

public class CallHistoryCustomField
{
    public int Id { get; set; }

    public CallHistoryCustomFieldSourceTable SourceTable { get; set; }

    public string SourceFieldName { get; set; }

    public string DisplayName { get; set; }

    public string Description { get; set; }

    public bool IsActive { get; set; }
}