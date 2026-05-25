using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class PersonGroupQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CatiDatabaseContext _databaseContext;
        private readonly SidQueries _sidQueries;
        
        public PersonGroupQueries (CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider, SidQueries sidQueries)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
            _sidQueries = sidQueries;
        }

        public IQueryable<PersonGroupInfo> GetNotAssignedGroups(int surveyId, int callCenterId)
        {
            return _databaseContext.PersonGroupInfo.FromSqlRaw($@"
                SELECT DISTINCT SID as Id, 
                    pg.Name as Name, 
                    pg.Description as Description, 
                    pg.InboundCallBehavior as InboundBehavior, 
                    pg.CallTransferBehavior as TransferBehavior
                    FROM BvPersonGroup as pg
                    LEFT JOIN BvPersonOrGroupAssignmentOnSurvey pga 
                    ON pg.SID = pga.PersonOrGroupId AND 
                        pga.SurveyId = @SurveyIdForExcludeAssignment AND 
                        pga.CallCenterId = @CallCenterId
                    WHERE pga.Id IS NULL OR @SurveyIdForExcludeAssignment IS NULL
            ", new SqlParameter("@CallCenterId", callCenterId), 
               new SqlParameter("@SurveyIdForExcludeAssignment", surveyId));
        }
        
        public async Task<int> CreatePersonGroup(int companyId, PersonGroup group)
        {
            var sid = await _sidQueries.GetNewSid(companyId);

            var query = "EXEC BvSpPersonGroup_Insert @SID, @Name, @Description, @InboundCallBehavior, @CallTransferBehavior";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query,
                    new
                    {
                        SID = sid,
                        Name = group.Name,
                        Description = group.Description,
                        InboundCallBehavior = group.InboundBehavior,
                        CallTransferBehavior = group.TransferBehavior
                    });
            }
            return sid;
        }

        public IQueryable<PersonGroupInfo> GetPersonGroupsIQueryable()
        {
            return _databaseContext.PersonGroupInfo.FromSqlRaw(@"
                SELECT 
                    SID as Id, 
                    Name as Name, 
                    Description as Description, 
                    InboundCallBehavior as InboundBehavior, 
                    CallTransferBehavior as TransferBehavior  
                FROM BvPersonGroup");
        }

        public async Task UpdatePersonGroup(int companyId, int groupId, PersonGroup group)
        {
            var query = "EXEC BvSpPersonGroup_Update @SID, @Name, @Description, @InboundCallBehavior, @CallTransferBehavior";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.QueryAsync(query,
                    new
                    {
                        SID = groupId,
                        Name = group.Name,
                        Description = group.Description,
                        InboundCallBehavior = group.InboundBehavior,
                        CallTransferBehavior = group.TransferBehavior
                    });
            }
        }

        public async Task<List<string>> GetGroupNamesByIds(int[] ids)
        {
            return await _databaseContext.BvPersonGroup.Where(x => ids.Contains(x.Sid)).Select(x => x.Name).ToListAsync();
        }
        public async Task<List<BvPersonGroup>> GetGroupsByNames(IEnumerable<string> names)
        {
            List<BvPersonGroup> result = new List<BvPersonGroup>();

            if (names == null || !names.Any())
            {
                return result;
            }

            result = await _databaseContext.BvPersonGroup.Where(x => names.Contains(x.Name)).ToListAsync();
            return result;
        }
    }
}
