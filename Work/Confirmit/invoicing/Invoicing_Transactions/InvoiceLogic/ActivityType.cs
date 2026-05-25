
namespace InvoicingTransactions.InvoiceLogic
{
    public class ActivityType
    {
        public int ID { get; set; }

        public string Description { get; set; }

        public string ApplicablePricing { get; set; }

        public double UnitCharge { get; set; }

        public string Display { get; set; }

        public ActivityType(int localId, string localDescription, string localApplicablePricing, double localUnitCharge, string localDisplay)
        {
            ID = localId ;
            Description = localDescription ;
            ApplicablePricing = localApplicablePricing ;
            UnitCharge = localUnitCharge ;
            Display = localDisplay;
        }
    }
}