using Confirmit.SurveyDesign.Model.Quotas;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class CellData
    {
        public int Id;
        public string Values;
        public int Counter;
        public int Limit;
        public bool IsDisabled;
        public QuotaLimitPriority Priority = QuotaLimitPriority.Medium;
    }
}