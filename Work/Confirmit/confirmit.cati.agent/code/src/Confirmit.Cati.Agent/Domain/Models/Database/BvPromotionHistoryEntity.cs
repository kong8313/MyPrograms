using System;

namespace Confirmit.Cati.Agent.Domain.Models.Database;

public class BvPromotionHistoryEntity
{
    public int ID { get; set; }
    
    public int SurveyId { get; set; }

    public DateTime FiredTime { get; set; }

    public int CallsToPromoteCount { get; set; }

    public int PromotedCallsCount { get; set; }

    public int CellId { get; set; }

    public string CellInfo { get; set; }

    public string QuotaName { get; set; }
}