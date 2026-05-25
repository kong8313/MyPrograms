using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class BulkCopy
{
    private const int BulkBatchSize = 1000;
    private const int BulkTimeoutInSeconds = 60 * 10;
    private const SqlBulkCopyOptions BulkDefaultOptions = SqlBulkCopyOptions.Default;

    public async Task Copy(
        SqlConnection connection,
        DataTable data,
        SqlTransaction transaction = null)
    {
        await Copy(
            connection,
            transaction,
            BulkDefaultOptions,
            BulkBatchSize,
            BulkTimeoutInSeconds,
            data);
    }

    private async Task Copy(
        SqlConnection connection, 
        SqlTransaction transaction, 
        SqlBulkCopyOptions bulkOptions, 
        int batchSize, 
        int timeout, 
        DataTable data)
    {
        
        var bulk = new SqlBulkCopy(connection, bulkOptions, transaction)
        {
            BatchSize = batchSize,
            BulkCopyTimeout = timeout,
            DestinationTableName = data.TableName
        };

        await bulk.WriteToServerAsync(data);
    }
}