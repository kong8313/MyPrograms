namespace Confirmit.Cati.Agent.Domain.Models.Database;

public class BvQuotaBalancingEntity
{
    public int SurveyId { get; set; }
   
    public int QuotaId { get; set; }
    
    public string QuotaName { get; set; }
   
    public int Priority { get; set; }
    
    public int PromotionThreshold { get; set; }
   
    public float PromotionCoefficient { get; set; }

    public string Name { get; set; }

    public string ProjectId
    {
        get => Name;
        set => Name = value;
    }
}