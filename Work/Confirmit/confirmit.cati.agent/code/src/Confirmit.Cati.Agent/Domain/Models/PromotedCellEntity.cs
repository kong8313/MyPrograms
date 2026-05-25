namespace Confirmit.Cati.Agent.Domain.Models;

public class PromotedCellEntity
{
    public int QuotaId { get; set; }
    public string QuotaName { get; set; }
    public int CellId { get; set; }
    public int Priority { get; set; }
    public double CallsCountNeededToComplete { get; set; }
    public double CallsCountNeededToPromote { get; set; }
}