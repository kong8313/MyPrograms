using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class SchedulingQueries
{
    private readonly SqlConnectionProvider _sqlConnectionProvider = new();
    
    public async Task CreateScheduleError(int companyId, BvScheduleError error)
    {
        var query =
            @"INSERT INTO BvScheduleError
                (
                    [ScheduleID],
                    [SurveySid],
                    [InterviewId],
                    [Timestamp],
                    [TriggeredBy],
                    [ExtendedStatus],
                    [RuleNumber],
                    [Action],
                    [Message]
                )
                VALUES
                (
                    @ScheduleID,
                    @SurveySid,
                    @InterviewId,
                    @Timestamp,
                    @TriggeredBy,
                    @ExtendedStatus,
                    @RuleNumber,
                    @Action,
                    @Message
                )";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        await connection.ExecuteAsync(query, error);
    }

    public async Task<int> GetScheduleId(int companyId)
    {
        using var command = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId).CreateCommand();
        command.CommandText = "SELECT MIN( ScheduleID ) FROM BvSchedule";
        return (int)await command.ExecuteScalarAsync();
    }
}