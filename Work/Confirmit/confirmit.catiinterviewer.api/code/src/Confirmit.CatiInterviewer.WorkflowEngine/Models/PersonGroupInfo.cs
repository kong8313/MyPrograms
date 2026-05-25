using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class PersonGroupInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAdministrative { get; set; }
        public TransferGroupBehavior TransferBehavior { get; set; }
    }
}