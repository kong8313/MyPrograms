namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation
{
    public class ReplicatedColumn
    {
        public ReplicatedColumn(string name, string alias)
        {
            Name = name;
            Alias = alias;
        }

        public string Name { get; private set; }
        public string Alias { get; private set; }
    }
}