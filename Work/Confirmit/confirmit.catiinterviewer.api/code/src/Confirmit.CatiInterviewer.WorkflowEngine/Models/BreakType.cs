namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class BreakType
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsPaid { get; set; }

        public int? YellowThreshold { get; set; }

        public int? RedThreshold { get; set; }

        public BreakType(int id, string name, string description, bool isPaid, int? yellowThreshold, int? redThreshold)
        {
            Id = id;
            Name = name;
            Description = description;
            IsPaid = isPaid;
            YellowThreshold = yellowThreshold;
            RedThreshold = redThreshold;
        }

        public BreakType()
        {
        }
    }
}
