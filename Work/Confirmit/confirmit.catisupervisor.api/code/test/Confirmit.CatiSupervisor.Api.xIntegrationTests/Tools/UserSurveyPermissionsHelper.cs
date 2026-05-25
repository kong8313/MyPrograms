using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.SurveyDesign.Model;
using Dapper;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools
{
    public class UserSurveyPermissionsHelper
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public UserSurveyPermissionsHelper()
        {
            _sqlConnectionProvider = new SqlConnectionProvider();
        }

        public async Task CreateUserSurveyPermission(int companyId, int surveySID, string userName)
        {
            var query = @"
                INSERT INTO BvUserSurveyPermission
                (
                    [SurveySID],
                    [UserName]
                )
                VALUES
                (
                    @SurveySID,
                    @UserName
                )
            ";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                SurveySID = surveySID,
                UserName = userName
            });
        }

        public async Task CreateUserCallCenterAssignment(int companyId, int callCenterId, string userName)
        {
            var query = @"
                INSERT INTO BvSupervisorAssignment
                (
                    [Name],
                    [CallCenterId]
                )
                VALUES
                (
                    @UserName,
                    @CallCenterId
                )
            ";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                UserName = userName,
                CallCenterId = callCenterId
            });
        }

    }
}
