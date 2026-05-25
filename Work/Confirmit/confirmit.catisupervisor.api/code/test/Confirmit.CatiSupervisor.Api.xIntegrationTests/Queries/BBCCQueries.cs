using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class BBCCQueries
{
    private readonly SqlConnectionProvider _sqlConnectionProvider = new();

    public async Task EmulateBBCCLogin(
        int interviewerId, int companyId, bool isLoggedInToDialer = false,
        int dialerId = 0, int surveySid = 0, int interviewState = 0, int stateChangeDifferenceInMinutes = 0,
        int interviewId = 0, TaskContext taskContext = null)
    {
        var query = @$"INSERT INTO [dbo].[BvTasks]
           ([SurveySID]
           ,[InterviewID]
           ,[PersonSID]
		   ,[StartSessionTime]
		   ,[EncryptionKey]
		   ,[EncryptionIV]
		   ,[CallCenterID]
		   ,[SessionId]
		   ,[StatusLogout]
		   ,[DialTypeId]
           ,[LoggedInToDialerState]
           ,[DialerId]
           ,[InterviewState]
           ,[TimeStateChanged]
           ,[JsonContext])
     VALUES
           (@SurveySid
           ,@InterviewId
           ,@InterviewerId
		   , GETDATE()
		   ,0x
		   ,0x
		   ,1
		   ,2076
           ,2
		   ,0
           ,{(isLoggedInToDialer ? '2' : '0')}
           ,{dialerId}
           ,@InterviewState
           ,DATEADD(mi,@StateChangeDifferenceInMinutes,GETUTCDATE())
           ,@JsonContext)";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        await connection.ExecuteAsync(query,
            new {
                InterviewerId = interviewerId, SurveySid = surveySid, InterviewState = interviewState,
                StateChangeDifferenceInMinutes = stateChangeDifferenceInMinutes, InterviewId = interviewId,
                JsonContext = taskContext != null ? JsonConvert.SerializeObject(taskContext) : null
            });
    }

    public async Task EmulateBBCCLogout(int interviewerId, int companyId)
    {
        var query = @"DELETE FROM [dbo].[BvTasks] WHERE PersonSID=@InterviewerId";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        await connection.ExecuteAsync(query, new { InterviewerId = interviewerId });
    }
}