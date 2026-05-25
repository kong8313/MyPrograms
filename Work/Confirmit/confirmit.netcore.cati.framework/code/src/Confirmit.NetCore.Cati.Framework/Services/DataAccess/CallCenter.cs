namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public class CallCenter
    {
        public CallCenter(int id, string name, int localTimezoneId)
        {
            Id = id;
            Name = name;
            LocalTimezoneId = localTimezoneId;
        }

        public int Id { get; }
        public string Name { get; }
        public int LocalTimezoneId { get; }
    }
}