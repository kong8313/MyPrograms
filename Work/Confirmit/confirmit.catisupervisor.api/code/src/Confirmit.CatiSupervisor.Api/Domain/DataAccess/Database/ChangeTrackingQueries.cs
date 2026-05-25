using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class ChangeTrackingQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public ChangeTrackingQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task EnableChangeTrackingForCATITables(int companyId)
    {
        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        var dbName = connection.Database;
        var tables = new[] { "BvSurvey", "BvTimeBreaksHistory", "BvHistory" };

        var enableDbTrackingSql = $@"
        IF NOT EXISTS (
            SELECT 1 FROM sys.change_tracking_databases 
            WHERE database_id = DB_ID('{dbName}')
        )
        BEGIN
            ALTER DATABASE [{dbName}] 
            SET CHANGE_TRACKING = ON 
            (CHANGE_RETENTION = 2 DAYS, AUTO_CLEANUP = ON);
        END;
    ";

        var enableTableTrackingSql = string.Join(Environment.NewLine, tables.Select(table => $@"
        IF NOT EXISTS (
            SELECT 1 FROM sys.change_tracking_tables 
            WHERE object_id = OBJECT_ID('dbo.{table}')
        )
        BEGIN
            ALTER TABLE dbo.{table}
                ENABLE CHANGE_TRACKING
                WITH (TRACK_COLUMNS_UPDATED = OFF);
        END;
    "));

        await connection.ExecuteAsync(enableDbTrackingSql + Environment.NewLine + enableTableTrackingSql);
    }
    
    public async Task EnableChangeTrackingForConfirmlog()
    {
        using var connection = _sqlConnectionProvider.ConfirmlogConnection;

        var dbName = connection.Database;
        var tables = new[] { "CatiInterviewerSessionHistory" };

        var enableDbTrackingSql = $@"
        IF NOT EXISTS (
            SELECT 1 FROM sys.change_tracking_databases 
            WHERE database_id = DB_ID('{dbName}')
        )
        BEGIN
            ALTER DATABASE [{dbName}] 
            SET CHANGE_TRACKING = ON 
            (CHANGE_RETENTION = 2 DAYS, AUTO_CLEANUP = ON);
        END;
    ";

        var enableTableTrackingSql = string.Join(Environment.NewLine, tables.Select(table => $@"
        IF NOT EXISTS (
            SELECT 1 FROM sys.change_tracking_tables 
            WHERE object_id = OBJECT_ID('dbo.{table}')
        )
        BEGIN
            ALTER TABLE dbo.{table}
                ENABLE CHANGE_TRACKING
                WITH (TRACK_COLUMNS_UPDATED = OFF);
        END;
    "));

        await connection.ExecuteAsync(enableDbTrackingSql + Environment.NewLine + enableTableTrackingSql);
    }
}