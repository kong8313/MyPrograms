namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class QuotaData
    {
        public int Id;
        public string Name;
        public bool IsOptimistic;
        public string[] Fields;
        public CellData[] Cells = { };
    }
}