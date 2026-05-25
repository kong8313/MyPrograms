using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class DatabaseServerPropertiesProvider
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    
    public DatabaseServerPropertiesProvider(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<EngineEdition> GetEngineEdition(int sqlServerId)
    {
        await using var connection = _sqlConnectionProvider.GetMasterConnectionForSpecificServer(sqlServerId);
        
        string query = "SELECT SERVERPROPERTY('EngineEdition')";
        
        var result = await connection.ExecuteScalarAsync<int>(query);

        return (EngineEdition)result;
    }
}