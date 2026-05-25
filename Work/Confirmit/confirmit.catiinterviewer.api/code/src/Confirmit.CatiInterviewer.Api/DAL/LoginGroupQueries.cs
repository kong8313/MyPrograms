using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class LoginGroupQueries : ILoginGroupQueries
    {
        private static readonly string DeleteQuery = $"DELETE FROM dbo.[BvLoginGroup]";
        
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public LoginGroupQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task TryDeleteByPersonIdAsync(int companyId, int personId)
        {
            var query = DeleteQuery + " WHERE PersonSID = @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }
        }
    }
}
