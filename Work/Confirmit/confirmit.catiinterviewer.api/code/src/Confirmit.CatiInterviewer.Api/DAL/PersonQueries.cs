using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class PersonQueries : IPersonQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly IMessageBrokerService _messageBrokerService;

        public PersonQueries(ISqlConnectionProvider sqlConnectionProvider, IMessageBrokerService messageBrokerService)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
            _messageBrokerService = messageBrokerService;
        }

        private const string SelectQuery = "SELECT @CompanyId as CompanyId, SID as Id, Name, FullName, PwdHashTxt, PwdSaltTxt, PwdSetDate, ManualSelection as TaskChoice, DialTypeId as DialType, CallCenterId, IsLocked, Type as AgentType, AllowedChoices as TaskChoicePermissions, AutomaticSurveyID as AutomaticSurveyId, AssignmentsListMode, Location, ImproperLogoutBBCC as ImproperLogout, EnableSoftphoneIntegration as IsSSOEnabled, PasswordNeedsChange FROM BvPerson";

        public async Task<Person> TryGetByNameAsync(int companyId, string name)
        {
            var query = SelectQuery + " WHERE Name = @Name";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Person>(query, new { CompanyId = companyId, Name = name });
            }
        }

        public async Task<Person> TryGetByIdAsync(int companyId, int personId)
        {
            var query = SelectQuery + " WHERE SID = @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Person>(query, new { CompanyId = companyId, PersonId = personId });
            }
        }

        public async Task LoginSpinUpAsync(int companyId, int personId)
        {
            var query = "EXEC BvSpLogin_SpinUp @PersonId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }
        }

        public async Task SetFailedLoginAttempts(int companyId, int personId, int count)
        {
            const string query = "UPDATE BvPersonFailedLoginAttempts SET Count = @Count WHERE PersonId = @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId, Count = count });
            }
        }

        public async Task<int> GetFailedLoginAttempts(int companyId, int personId)
        {
            var query = "SELECT [Count] FROM BvPersonFailedLoginAttempts WHERE PersonId = @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<int>(query, new { PersonId = personId });
            }
        }

        public async Task LockPerson(int companyId, int personId, bool isLocked, DateTime? lockedDate)
        {
            var query = "UPDATE BvPerson SET IsLocked = @IsLocked, LockedDate = @LockedDate WHERE SID = @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId, IsLocked = isLocked, LockedDate = lockedDate });
            }

            _messageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvPerson");
        }

        public async Task SavePassword(int companyId, int personId, string passwordHash, string salt, DateTime passwordSetDate)
        {
            var query = "UPDATE BvPerson SET PwdHashTxt = @PasswordHash, PwdSaltTxt = @Salt, PwdSetDate = @PasswordSetDate WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new {
                    PasswordHash = passwordHash,
                    Salt = salt,
                    PersonID = personId,
                    PasswordSetDate = passwordSetDate
                });
            }

            _messageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvPerson");
        }

        public async Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode selectedTaskChoice)
        {
            var query = "UPDATE BvPerson SET ManualSelection = @ManualSelection WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId, ManualSelection = selectedTaskChoice });
            }

            _messageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvPerson");
        }

        public async Task ClearImproperLogoutFlag(int companyId, int personId)
        {
            var query = "UPDATE BvPerson SET ImproperLogoutBBCC = 0 WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }

            _messageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvPerson");
        }

        public async Task<int[]> GetGroups(int companyId, int personId)
        {
            var query = "EXEC BvSpGetUserGroups @PersonId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<int>(query, new { PersonId = personId })).ToArray();
            }
        }

        public async Task<PersonGroup> TryGetGroupByName(int companyId, string name)
        {
            var query = "SELECT SID as Id, Name, CallTransferBehavior as TransferBehavior, IsAdministrative FROM BvPersonGroup WHERE Name = @Name";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QuerySingleOrDefaultAsync<PersonGroup>(query, new { Name = name }));
            }
        }

        public async Task<Person> TryGetActiveWebPersonByNameAsync(int companyId, string name)
        {
            string query = $"SELECT p.* FROM ({SelectQuery}) p INNER JOIN BvTasks t ON t.PersonSID = p.[Id] WHERE p.Name = @Name AND t.IsWebConsole = 1";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Person>(query, new { CompanyId = companyId, Name = name });
            }
        }

        public async Task SetPasswordUpdated(int companyId, int personId)
        {
            var query = "UPDATE BvPerson SET PasswordNeedsChange = 0 WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }
        }
        
        public async Task SetDialType(int companyId, int personId, DialType dialType)
        {
            var query = "UPDATE BvPerson SET DialTypeId = @DialType WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId, DialType = dialType });
            }
        }

        public async Task SaveOriginalManualTaskChoice(int companyId, int personId)
        {
            var query = "UPDATE BvPerson SET [ManualSelectionOnLogin] = [ManualSelection], [AllowedChoicesOnLogin] = [AllowedChoices] WHERE [SID]=@PersonID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }
        }

        public async Task SynchronizeTaskChoices(int companyId, int personId)
        {
            var query = @"UPDATE BvPerson SET 
                    [ManualSelection] = [ManualSelectionOnLogin], 
                    [AllowedChoices] = [AllowedChoicesOnLogin], 
                    [ManualSelectionOnLogin] = NULL, 
                    [AllowedChoicesOnLogin] = NULL 
                WHERE [SID]=@PersonID AND [ManualSelectionOnLogin] IS NOT NULL";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { PersonId = personId });
            }
        }

        public async Task<List<PersonWithTask>> GetPersonsWithTasksByType(int companyId, string companyName, AgentType agentType,
            bool? isLocked)
        {
            var query = $@"SELECT @CompanyId as CompanyId, @CompanyName as CompanyName, SID as Id, Name, FullName, PwdHashTxt, PwdSaltTxt, PwdSetDate, ManualSelection as TaskChoice, p.DialTypeId as DialType, p.CallCenterId, IsLocked, Type as AgentType, AllowedChoices as TaskChoicePermissions, AutomaticSurveyID as AutomaticSurveyId, AssignmentsListMode, Location, ImproperLogoutBBCC as ImproperLogout, EnableSoftphoneIntegration as IsSSOEnabled, PasswordNeedsChange, 
                        {TaskQueries.Columns.StringJoin(format: "t.{0}")}
                        FROM BvPerson p
	                    LEFT JOIN BvTasks t ON p.SID = t.PersonSID
	                    WHERE p.Type = @Type {(isLocked != null ? "AND IsLocked = @IsLocked" : "")}";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<PersonWithTask, DbTask, PersonWithTask>(
                    query,
                    (person, task) =>
                    {
                        person.Task = task;
                        return person;
                    },
                    new {CompanyId = companyId, CompanyName = companyName, Type = (int)agentType, IsLocked = isLocked},
                    splitOn: "SurveySID"
                )).ToList();
            }
        }
    }
}