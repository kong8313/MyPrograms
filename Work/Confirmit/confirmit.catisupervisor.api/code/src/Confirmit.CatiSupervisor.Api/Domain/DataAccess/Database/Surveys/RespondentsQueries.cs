using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys
{
    public class RespondentsQueries : IRespondentsQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly IUserInfoProvider _userInfoProvider;

        public RespondentsQueries(ISqlConnectionProvider sqlConnectionProvider, IUserInfoProvider userInfoProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
            _userInfoProvider = userInfoProvider;
        }

        public async Task<int> GetRespondentsNumber(string projectId)
        {
            var scheme = DbLib.GetSurveySchemaName(projectId, DatabaseConstants.DatabaseType.Production);

            var query = $"SELECT COUNT(*) FROM [{scheme}].[respondent]";

            using (var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetSurveyAdminConnectInfo(projectId, DatabaseConstants.DatabaseType.Production)))
            {
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }

        public async Task<int> GetCatiInterviewsNumber(string projectId)
        {
            var query = @"SELECT COUNT(*) 
                          FROM BvInterview i 
                          INNER JOIN BvSurvey s ON i.SurveySid = s.Sid
                          WHERE s.Name = @ProjectId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfoProvider.CompanyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { ProjectId = projectId});
            }
        }
    }
}