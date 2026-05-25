namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class HistoryCustomField
    {
        public int Id { get; set; }
        public int SourceTable { get; set; }
        public string SourceFieldName { get; set; }
        public bool IsActive { get; set; }
        public string Value { get; set;}
    }
}
