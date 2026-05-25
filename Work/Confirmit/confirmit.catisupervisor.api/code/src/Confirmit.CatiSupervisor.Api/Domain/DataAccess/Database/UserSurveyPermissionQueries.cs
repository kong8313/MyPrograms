using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class UserSurveyPermissionQueries : IUserSurveyPermissionQueries
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly IUserInfoProvider _userInfoProvider;

        public UserSurveyPermissionQueries (CatiDatabaseContext databaseContext, IUserInfoProvider userInfoProvider)
        {
            _databaseContext = databaseContext;
            _userInfoProvider = userInfoProvider;
        }

        public async Task WriteUserSurveyPermissionToDb(IEnumerable<string> allowedSurveys)
        {
            using (var transaction = _databaseContext.Database.BeginTransaction())
            {
                await _databaseContext.Database.ExecuteSqlRawAsync("BvSpUserSurveyPermission_Delete @p0, @p1", _userInfoProvider.UserName, null);

                var surveyNames = allowedSurveys as string[] ?? allowedSurveys.ToArray();

                await _databaseContext.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO BvUserSurveyPermission(UserName, SurveySID)
                    SELECT @p0, SID
                    FROM BvSurvey
                    INNER JOIN STRING_SPLIT(@p1, ',') ON value = BVSurvey.Name
                    WHERE NOT EXISTS( SELECT * 
                                      FROM BvUserSurveyPermission
                    WHERE UserName = @p0 AND
                    SurveySID = SID)", _userInfoProvider.UserName,
                    string.Join(",", surveyNames));

                transaction.Commit();
            }
        }
    }
}