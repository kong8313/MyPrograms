using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class ContextInfoQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public ContextInfoQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task WriteContextInfo(int companyId, int operationId, OperationType operationType, int callCenterId, int its = 0, DialingMode dialMode = 0)
    {
        //in some cases we pass NotDefined=-1 to ITS 
        its = its == -1 ? 0 : its;
        var query = $@"DECLARE @Context VARBINARY(128)
            SET @Context = CONVERT(VARBINARY(128), '{its},{operationId},{(int)operationType},{callCenterId},{(int)dialMode}')
            SET CONTEXT_INFO @Context";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await connection.ExecuteAsync(query);
    }

    public async Task ResetContextInfo(int companyId)
    {
        var query = @"SET CONTEXT_INFO 0x";
        
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await connection.ExecuteAsync(query);
    }
}