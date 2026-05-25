using System;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.DataAccess
{
    public class ActivityLogDatabaseWriter
    {
        private readonly IConnectInfo _confirmlogConnectInfo;

        public ActivityLogDatabaseWriter()
        {
            _confirmlogConnectInfo = DbLib.GetConfirmlogConnectInfo();
        }

        public async Task SaveAsync(ManagementActivityEventEntity entity)
        {
            const string sql = @"INSERT INTO [dbo].[CatiManagementActivity]
           ([EventTypeId],[EventTypeName],[ServerName],[CompanyId],[UserId],[StartTime],[FinishTime],[Duration],[ObjectId],[ObjectName],[Details])
       VALUES
           (@EventTypeId,@EventTypeName,@ServerName,@CompanyId,@UserId,@StartTime,@FinishTime,@Duration,@ObjectId,@ObjectName,@Details)";

            var parameters = new[]
            {
                new SqlParameter("EventTypeId", entity.EventTypeId),
                new SqlParameter("EventTypeName", entity.EventTypeName),
                new SqlParameter("ServerName", entity.ServerName),
                new SqlParameter("CompanyId", entity.CompanyId),
                new SqlParameter("UserId", (object) entity.UserId ?? DBNull.Value),
                new SqlParameter("StartTime", entity.StartTime),
                new SqlParameter("FinishTime", entity.FinishTime),
                new SqlParameter("Duration", entity.Duration),
                new SqlParameter("ObjectId", entity.ObjectId),
                new SqlParameter("ObjectName", (object) entity.ObjectName ?? DBNull.Value),
                new SqlParameter("Details", (object) entity.DetailsXml ?? DBNull.Value)
            };

            try
            {
                using (var sqlConnection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(_confirmlogConnectInfo))
                {
                    await sqlConnection.OpenAsync();

                    var command = sqlConnection.CreateCommand(sql);
                    command.Parameters.AddRange(parameters);

                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error during activity log event commit:" + Environment.NewLine + ex);
            }
        }
    }
}