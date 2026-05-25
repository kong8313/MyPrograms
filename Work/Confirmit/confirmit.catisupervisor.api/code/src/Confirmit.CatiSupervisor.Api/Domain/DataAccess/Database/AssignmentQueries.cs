using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.SurveyDesign.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class AssignmentQueries
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly IUserInfoProvider _userInfoProvider;

        public AssignmentQueries(CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider, IUserInfoProvider userInfoProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
            _userInfoProvider = userInfoProvider;
        }

        public class InterviewerAssignment
        {
            public int SurveyId { get; set; }
            public string ProjectId { get; set; }
            public string SurveyName { get; set; }
            public int ResourceId { get; set; }
            public string ResourceName { get; set; }
            public int Type { get; set; }
            public int Count { get; set; }
        }

        public async Task<List<InterviewerAssignment>> GetInterviewerAssignmentsAsync(int personId, string supervisorName, int callCenterId)
        {
            var query = "EXEC BvSpPerson_GetAssignments @PersonSID, @UserName, @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfoProvider.CompanyId))
            {
                var result = await connection.QueryAsync<InterviewerAssignment>(query,
                    new
                    {
                        PersonSID = personId,
                        UserName = supervisorName,
                        CallCenterId = callCenterId
                    });

                return result.ToList();
            }
        }
        public async Task<int> AssignPersonToSurveyAsync(BvPerson person, BvSurvey survey)
        {
            var query = "EXEC BvSpAssignment_Insert 0, @SurveyId, 0, @PersonSID, 2, 0, @CallCenterId";

            return await _databaseContext.Database.ExecuteSqlRawAsync(query,
                new SqlParameter("@SurveyId", survey.Sid),
                new SqlParameter("@PersonSID", person.Sid),
                new SqlParameter("@CallCenterId", person.CallCenterId));
        }
        public IQueryable<SurveyAssignmentListItem> GetSurveyAssignmentsAsync(int surveyId, int callCenterId)
        {
            var query = $@"
                        SELECT 
                            BvPersonOrGroupAssignmentOnSurvey.PersonOrGroupId AS PersonId,
                            BvViewPersonAndGroup.[Name] AS Name,
                            BvViewPersonAndGroup.IsGroup AS Type,
                            BvSurvey.SID AS SurveyId,
                            {(int)AssignmentLevel.Survey} AS AssignmentLevel,
                            0 AS AssignedCallsCount
                        FROM 
                            BvFnPersonOrGroupAssignmentOnSurvey_Get(@CallCenterID) AS BvPersonOrGroupAssignmentOnSurvey
                        INNER JOIN 
                            BvSurvey ON BvPersonOrGroupAssignmentOnSurvey.SurveyId = BvSurvey.SID
                        INNER JOIN 
                            BvViewPersonAndGroup ON BvPersonOrGroupAssignmentOnSurvey.PersonOrGroupId = BvViewPersonAndGroup.SID
                        WHERE 
                            BvSurvey.SID = @SurveySID

                        UNION ALL

                        SELECT 
                            BvSvySchedule.ExplicitSID AS PersonId,
                            pag.[Name] AS Name,
                            pag.IsGroup AS Type,
                            BvSurvey.SID AS SurveyId,
                            {(int)AssignmentLevel.Call} AS AssignmentLevel,
                            COUNT(*) AS AssignedCallsCount
                        FROM 
                            BvSvySchedule WITH (NOLOCK)
                        INNER JOIN 
                            BvSurvey ON BvSvySchedule.SurveySID = BvSurvey.SID
                        INNER JOIN 
                            BvFnPersonAndGroup_Get(@CallCenterID) AS pag ON BvSvySchedule.ExplicitSID = pag.SID
                        WHERE 
                            BvSvySchedule.SurveySID = @SurveySID
                            AND BvSvySchedule.CallState > 0
                        GROUP BY 
                            BvSvySchedule.ExplicitSID, 
                            pag.[Name], 
                            pag.IsGroup,
                            BvSurvey.SID";

            var result = _databaseContext.SurveyAssignmentItem.FromSqlRaw(query, new SqlParameter("@SurveySID", surveyId), new SqlParameter("@CallCenterId", callCenterId));
            return result;
        }

        public async Task<int> AssignResourceToSurvey(int surveySID, int personOrGroupSID, int callCenterId)
        {
            var parameters = new
            {
                SID = 0,
                SurveySID = surveySID,
                InterviewSID = 0,
                PersonSID = personOrGroupSID,
                RoleID = 2,
                FromCall = 0,
                CallCenterID = callCenterId,
            };

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfoProvider.CompanyId))
            {
                var assignedOpirationsCount = await connection.ExecuteScalarAsync<int>("BvSpAssignment_Insert", parameters, commandType: CommandType.StoredProcedure);

                return assignedOpirationsCount;
            }
        }

        public async Task<int> DeassignResourceFromSurvey(int surveySID, int personOrGroupSID, int callCenterId)
        {
            var parameters = new
            {
                SurveySID = surveySID,
                Count = 0,
                PersonSID = personOrGroupSID,
                RoleID = 2,
                CallCenterID = callCenterId,
            };

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfoProvider.CompanyId))
            {
                var assignedOpirationsCount = await connection.ExecuteScalarAsync<int>("BvSpAssignment_Delete", parameters, commandType: CommandType.StoredProcedure);

                return assignedOpirationsCount;
            }
        }

        public async Task<int> DeassignResourceFromSurveyCall(int surveySID, int personOrGroupSID, int callCenterId)
        {
            var parameters = new
            {
                SurveySID = surveySID,
                Count = 1,
                PersonSID = personOrGroupSID,
                RoleID = 2,
                CallCenterID = callCenterId,
            };

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfoProvider.CompanyId))
            {
                var assignedOpirationsCount = await connection.ExecuteScalarAsync<int>("BvSpAssignment_Delete", parameters, commandType: CommandType.StoredProcedure);

                return assignedOpirationsCount;
            }
        }

    }
}