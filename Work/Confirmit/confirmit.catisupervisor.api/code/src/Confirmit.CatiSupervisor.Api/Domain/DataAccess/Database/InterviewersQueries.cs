using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class InterviewersQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CatiDatabaseContext _databaseContext;

        public InterviewersQueries(CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        private string GetInterviewersQuery(string additionalQueryPart = "")
        {
            return $@"SELECT DISTINCT 
                    [BvPerson].[SID] AS Id,
                    [BvPerson].[Name] AS Name,
                    [BvPerson].[Description] AS Description,
                    CAST(CASE WHEN t.[PersonSID] IS NULL THEN 0 ELSE 1 END AS BIT) AS [LoggedIn],
                    [BvPerson].[ManualSelection] AS AgentTaskChoiceMode,
                    [BvPerson].[AllowedChoices] AS AllowedChoices,
                    ISNULL(s.Name, '') AS ProjectId,
                    [BvPerson].[IsLocked] AS IsLocked,
                    [BvPerson].[LockedDate] AS LockedDate,
                    [BvCallGroup].[ID] AS CallGroupId,
                    ISNULL([BvCallGroup].[Name], '') AS CallGroupName,
                    [BvPerson].[Location] AS Location,
                    CAST([BvPerson].[DialTypeId] AS INTEGER) AS DialType,
                    CAST([BvPerson].[Type] AS INTEGER) AS AgentType,
                    '[' + ISNULL(STRING_AGG('{"\""}' + STRING_ESCAPE(BvPersonGroup.Name, 'json') + '{"\""}', ',') 
                         WITHIN GROUP (ORDER BY BvPersonGroup.Name), '') + ']' AS GroupNamesJson
                FROM BvFnPerson_Get(@CallCenterId) AS BvPerson
                LEFT JOIN [BvCallGroup]
                    ON [BvPerson].[CallGroupID] = [BvCallGroup].ID
                LEFT JOIN [dbo].[BvMembership]
                    ON [BvMembership].[ObjectSID] = [BvPerson].[SID]
                LEFT JOIN [dbo].[BvPersonGroup]
                    ON [BvMembership].[ContainerSID] = [BvPersonGroup].[SID]
                LEFT JOIN dbo.BvTasks t
                    ON [BvPerson].SID = t.PersonSID
                LEFT JOIN dbo.BvSurvey s
                    ON s.SID = t.SurveySID AND s.State <> 2
                {additionalQueryPart}
                GROUP BY 
                    [BvPerson].[SID], 
                    [BvPerson].[Name], 
                    [BvPerson].[Description], 
                    t.[PersonSID],
                    [BvPerson].[ManualSelection],
                    [BvPerson].[AllowedChoices],
                    s.Name, 
                    [BvPerson].[IsLocked], 
                    [BvPerson].[LockedDate], 
                    [BvCallGroup].[ID],
                    [BvCallGroup].[Name], 
                    [BvPerson].[Location],
                    [BvPerson].[DialTypeId],
                    [BvPerson].[Type]";
        }

        public IQueryable<InterviewersListItem> GetInterviewersListIQueryable(int callCenterId)
        {
            return _databaseContext.InterviewersListItem.FromSqlRaw(
                GetInterviewersQuery(), 
                new SqlParameter("@CallCenterId", callCenterId));
        }

        public IQueryable<InterviewersListItem> GetNotAssignedInterviewers(int surveyId, int callCenterId)
        {
            var additionalQueryPart = @"LEFT JOIN BvPersonOrGroupAssignmentOnSurvey pga 
                    ON BvPerson.SID = pga.PersonOrGroupId AND 
                       pga.SurveyId = @SurveyIdForExcludeAssignment AND 
                       pga.CallCenterId = @CallCenterId
                WHERE pga.Id IS NULL OR @SurveyIdForExcludeAssignment IS NULL
";
            return _databaseContext.InterviewersListItem.FromSqlRaw(
                GetInterviewersQuery(additionalQueryPart), 
                new SqlParameter("@CallCenterId", callCenterId), 
                new SqlParameter("@SurveyIdForExcludeAssignment", surveyId));
        }

        public async Task<IEnumerable<ChatInterviewerModel>> SearchInterviewersByName(int companyId, int callCenterId, string name)
        {
            var nameWithEscapedWildCards = Regex.Replace(name, @"([%[\]_^-])", "[$1]");
            var query = "SELECT Name, SID as Id FROM BvPerson WHERE Name LIKE @Name AND CallCenterId = @CallCenterId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ChatInterviewerModel>(query, new { Name = $"%{nameWithEscapedWildCards}%", CallCenterId = callCenterId });
            }
        }

        public async Task<BvPerson> TryGetByIdAsync(int callCenterId, int personId)
        {
            var query = "SELECT * FROM [dbo].[BvFnPerson_Get](@CallCenterId) WHERE SID = @PersonId";

            return await _databaseContext.BvPerson.FromSqlRaw(query,
                    new SqlParameter("@CallCenterId", callCenterId),
                    new SqlParameter("@PersonId", personId))
                .SingleOrDefaultAsync();
        }

        public async Task<BvPerson> GetByIdAsync(int personId)
        {
            return await _databaseContext.BvPerson.Where(x => x.Sid == personId).SingleOrDefaultAsync();
        }

        public async Task<IEnumerable<BvPerson>> GetAllAsync(int callCenterId, string name)
        {
            return await _databaseContext.BvPerson.Where(x => x.CallCenterId == callCenterId && (name == null || x.Name == name)).ToListAsync();
        }

        public async Task UpdateAsync(BvPerson person)
        {
            _databaseContext.BvPerson.Update(person);
            await _databaseContext.SaveChangesAsync();
        }

        /// <summary>
        ///     Based on
        ///     https://stashosl.firmglobal.com/projects/HRZ/repos/cati/browse/Confirmit.CATI.Core/Services/PersonServiceImplementation/PersonService.cs
        ///     Automatic survey ClearResourceAutoSurvey and OnPersonMemberShipUpdate methods not implemented
        /// </summary>
        // TODO: Implement missing methods and deassign previous parents group
        public async Task SetParentGroups(int companyId, int personId, int[] parentGroups)
        {
            if (parentGroups.Length == 0)
            {
                var rootGroup = await GetCatiRootID(companyId);
                parentGroups = new[] { rootGroup };
            }

            var existingGroups = await GetParentGroups(companyId, personId);
            bool isAssignChanges = false;

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                foreach (var parentGroupId in parentGroups)
                {
                    if (!existingGroups.Any(existingParentGroupId => existingParentGroupId == parentGroupId))
                    {
                        var query = "EXEC BvSpMembership_Insert @ContainerSID, @ObjectSID";
                        await connection.QueryAsync(query,
                            new {
                                ContainerSID = parentGroupId,
                                ObjectSID = personId,
                            });
                        isAssignChanges = true;
                    }
                }

                if (isAssignChanges)
                {
                    var query = "EXEC BvSpPerson_SpinUp @PersonSID";
                    await connection.QueryAsync(query, new { PersonSID = personId });
                }
            }
        }

        public async Task<List<int>> GetInterviewersWithWrongAutomaticSurvey(int companyId, int surveyId, int interviewerId, int callCenterId)
        {
            var parameters = new
            {
                SurveySID = surveyId,
                PersonSID = interviewerId,
                CallCenterID = callCenterId,
            };

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var result = await connection.QueryAsync("BvSpPerson_GetPersonsWithWrongAutomaticSurvey", parameters, commandType: CommandType.StoredProcedure);
                return result.Select(x => (int)x.PersonSID).ToList();
            }
        }

        private async Task<int> GetCatiRootID(int companyId)
        {
            var query = "EXEC BvSpPersonGroup_GetRootGroup";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var catiRootId = await connection.ExecuteScalarAsync<int>(query);
                return catiRootId;
            }
        }

        public async Task<IEnumerable<int>> GetParentGroups(int companyId, int personId)
        {
            var query = "SELECT ContainerSID FROM BvMembership WHERE ObjectSID = @ObjectSID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<int>(query, new { ObjectSID = personId });
            }
        }

        public async Task<List<int>> GetInterviewerIdsByGroups(IEnumerable<int> groupIds)
        {
            return await _databaseContext.BvMembership.Where(x => groupIds.Contains(x.ContainerSid)).Select(x => x.ObjectSid).ToListAsync();
        }

        public async Task<List<string>> GetInterviewerNamesByIds(IEnumerable<int> ids)
        {
            return await _databaseContext.BvPerson.Where(x => ids.Contains(x.Sid)).Select(x => x.Name).ToListAsync();
        }
        public async Task<IEnumerable<BvPerson>> GetInterviewersByNames(IEnumerable<string> names, int callCenterId)
        {
            List<BvPerson> result = new List<BvPerson>();

            if (names == null || !names.Any())
            {
                return result;
            }

            result = await _databaseContext.BvPerson.Where(x => names.Contains(x.Name) && x.CallCenterId == callCenterId).ToListAsync();
            return result;
        }

        public async Task<List<BvPerson>> SearchAsync(int companyId, int callCenterId, string searchText)
        {
            var query = @"SELECT TOP 100 * FROM BvPerson 
                            WHERE (Name like '%' + @SearchText + '%'  ESCAPE '\' OR Description like '%' + @SearchText + '%'  ESCAPE '\')
                            AND CallCenterId = @CallCenterId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvPerson>(query, new { SearchText = searchText, CallCenterId = callCenterId })).ToList();
            }
        }

        public async Task<List<BvSpGetPersonGroupEntity>> SearchGroupsAsync(int companyId, int callCenterId, string searchText)
        {
            var query = "EXEC BvSpGetPersonGroups @Filter, @CallCenterId";
            
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvSpGetPersonGroupEntity>(query, new { Filter = $"%{searchText}%", CallCenterId = callCenterId })).ToList();
            }
        }
    }
}
