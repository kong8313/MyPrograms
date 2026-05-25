using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class AppointmentQueries
{
    private readonly CatiDatabaseContext _databaseContext;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public AppointmentQueries(CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
    {
        _databaseContext = databaseContext;
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<BvAppointment> GetNewlyCreatedAppointment(int companyId, int surveyId, int interviewId)
    {
        var query = @"SELECT * FROM [BvAppointment] WHERE [SurveySID] = @SurveySID AND [InterviewSID] = @InterviewID AND [State] = @State";

        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            return await connection.QueryFirstOrDefaultAsync<BvAppointment>(query,
                new {
                    SurveySID = surveyId,
                    InterviewID = interviewId,
                    State = AppointmentState.ActiveWithoutCall
                });
        }
    }
}