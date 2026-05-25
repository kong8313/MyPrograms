using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaCellsUpdateResult
{
    public List<int> OpenedAnyCellsIds { get; set; }
    public List<int> ClosedAnyCellsIds { get; set; }

    public QuotaCellsUpdateResult()
    {
        OpenedAnyCellsIds = new List<int>();
        ClosedAnyCellsIds = new List<int>();
    }
}