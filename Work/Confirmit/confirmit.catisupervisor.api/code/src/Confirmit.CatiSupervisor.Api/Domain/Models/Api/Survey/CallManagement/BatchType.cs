namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public enum BatchType
    {
        FilteredByCells,
        FilteredByClosedQuotaCell,
        FilteredByOpenedQuotaCell,
        Filtered,
        Selected,
        Queried,
        FilteredByBlacklist
    }
}