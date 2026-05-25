using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Dapper;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class BlacklistBuilder : BaseObjectBuilder<BlacklistItem>
    {
        public BlacklistBuilder(TestBuilder builder, TestContext context, BlacklistItem data) : base(builder, context, data)
        {
        }

        public override Task CreateAsync()
        {
            AddToCATIBlacklist();
            Context.BlackListItems.TryAdd(Data.Tag, new BlacklistItemRef(Data));

            return Task.CompletedTask;
        }

        private void AddToCATIBlacklist()
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(Context.Company.Id)))
            {
                var query = $"INSERT INTO [BvTelephoneBlacklist] (TelephoneNumber, Type) values (@TelephoneNumber, @Type)";

                connection.Execute(query, new { TelephoneNumber = Data.TelephoneNumber, Type = (int)Data.Type });
            }
        }
    }
}
