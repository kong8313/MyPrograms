using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class AppointmentQueries : IAppointmentQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public AppointmentQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int> InsertAsync(int companyId, Appointment appointment)
        {
            const string query = @"
                INSERT INTO [dbo].[BvAppointment] (
                    SurveySID,
                    InterviewSID,
                    Time,
                    ExpTime,
                    RespondentName,
                    State,
                    ContactName,
                    TZID
                )
                VALUES (
                    @SurveySID,
                    @InterviewSID,
                    @Time,
                    @ExpTime,
                    @RespondentName,
                    @State,
                    @ContactName,
                    @TZID
                )
                SELECT SCOPE_IDENTITY()";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
                return await connection.QuerySingleAsync<int>(query, new
                {
                    SurveySID = appointment.SurveyId,
                    InterviewSID = appointment.InterviewId,
                    appointment.Time,
                    appointment.ExpTime,
                    appointment.RespondentName,
                    appointment.State,
                    ContactName = appointment.ContactName ?? "",
                    TZID = appointment.TimeZoneId,
                });
        }

        public async Task TryDeleteActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId)
        {
            var query = @"DELETE FROM dbo.[BvAppointment] 
                          WHERE SurveySID = @SurveyId AND InterviewSID = @InterviewId AND State = 0"; //active means State = 0

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
                await connection.ExecuteAsync(query, new { SurveyId = surveyId, InterviewId = interviewId });
        }

        public async Task<IEnumerable<Appointment>> GetActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId)
        {
            const string query = @"
                SELECT
                    ID as Id,
                    InterviewSID as InterviewId,
                    ContactName,
                    Time,
                    ExpTime,
                    State,
                    TZID as TimeZoneId
                FROM [dbo].[BvAppointment]
                WHERE SurveySID = @SurveyId AND InterviewSID = @InterviewId AND State = 0";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
                return (await connection.QueryAsync<Appointment>(query,
                    new { SurveyId = surveyId, InterviewId = interviewId }));
        }

        public async Task<IEnumerable<BvSpGetAllAppointmentsForUserEntity>> GetAllAsync(int companyId, int personId)
        {
            var query = "EXEC BvSpGetAllAppointmentsForUser @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                 return await connection.QueryAsync<BvSpGetAllAppointmentsForUserEntity>(query, new { PersonId = personId });
            }
        }
    }
}
