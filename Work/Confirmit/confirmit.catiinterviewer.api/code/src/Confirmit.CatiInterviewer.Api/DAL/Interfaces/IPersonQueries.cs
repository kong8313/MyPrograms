using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IPersonQueries
    {
        Task<Person> TryGetByNameAsync(int companyId, string name);
        Task<Person> TryGetByIdAsync(int companyId, int personId);
        Task LoginSpinUpAsync(int companyId, int personId);
        Task<int> GetFailedLoginAttempts(int companyId, int personId);
        Task SetFailedLoginAttempts(int companyId, int personId, int count);
        Task LockPerson(int companyId, int personId, bool isLocked, DateTime? lockedDate);
        Task SavePassword(int companyId, int personId, string passwordHash, string salt, DateTime passwordSetDate);
        Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode taskChoice);
        Task ClearImproperLogoutFlag(int companyId, int personId);
        Task<int[]> GetGroups(int companyId, int personId);
        Task<PersonGroup> TryGetGroupByName(int companyId, string name);
        Task<Person> TryGetActiveWebPersonByNameAsync(int companyId, string name);
        Task SetPasswordUpdated(int companyId, int personId);
        Task SetDialType(int companyId, int personId, DialType dialType);
        Task SaveOriginalManualTaskChoice(int companyId, int personId);
        Task SynchronizeTaskChoices(int companyId, int personId);
        Task<List<PersonWithTask>> GetPersonsWithTasksByType(int companyId, string companyName, AgentType agentType, bool? isLocked = null);
    }
}