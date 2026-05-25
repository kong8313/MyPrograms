namespace Confirmit.CatiInterviewer.Api.Common.Models
{
    public class ReplicationColumn
    {
        public int TableId { get; set; }
        public int ColumnId { get; set; }
        public string ColumnName { get; set; }
        public int ColumnType { get; set; }
        public int? ColumnMaxLength { get; set; }
    }
}
