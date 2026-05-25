using System.ComponentModel.DataAnnotations.Schema;
using Confirmit.SurveyDesign.Model.Quotas;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class QuotaCellWithAggregatedData
{
    public string Id { get; set; }
    public int CellId { get; set;}
    public int QuotaId { get; set; }
    public string QuotaName { get; set; }
    public string Criteria { get; set; }
    [NotMapped]
    public string[] CriteriaWithLabels { get; set; }
    public int Limit { get; set; }
    public int Counter { get; set; }
    public int CounterPercentage { get; set; }
    public int Remaining { get; set; }
    public int? OptimisticTotalLimit { get; set; }
    public int? InProgress { get; set; }
    public int? ScheduledCalls { get; set; }
    public int? EnabledCalls { get; set; }
    public int? DailyAchievedCount { get; set; }
    [NotMapped]
    public QuotaLimitPriority? BalancingPriority { get; set; }
    public bool IsDisabled { get; set; }
    public bool IsFCD { get; set; }
}