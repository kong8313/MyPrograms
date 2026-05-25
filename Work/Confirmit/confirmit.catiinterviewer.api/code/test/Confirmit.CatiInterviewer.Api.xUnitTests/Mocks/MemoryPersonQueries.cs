using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryPersonQueries : IPersonQueries
    {
        private readonly TestContext _context;
        private readonly MemoryTaskQueries _taskQueries;
        private readonly List<PersonData> _persons = new List<PersonData>();
        private readonly List<PersonGroup> _groups = new List<PersonGroup>();

        public MemoryPersonQueries(TestContext context, MemoryTaskQueries taskQueries)
        {
            _context = context;
            _taskQueries = taskQueries;

            foreach (var personRef in context.Persons)
            {
                _persons.Add(ConvertToPersonData(context.Company.Id, personRef.Value));
            }

            foreach (var groupRef in context.PersonGroups)
            {
                _groups.Add(ConvertToGroupData(groupRef.Value));
            }

        }

        public Task<Person> TryGetByNameAsync(int companyId, string name)
        {
            var result = GetByPredicate(companyId, x => x.Name == name);

            return Task.FromResult((Person)result);
        }

        private PersonData GetByPredicate(int companyId, Func<PersonData, bool> predicate)
        {
            if (companyId == _context.Company.Id)
            {
                return _persons.Where(predicate).SingleOrDefault();
            }

            return null;
        }

        public Task<Person> TryGetByIdAsync(int companyId, int personId)
        {
            var result = GetByPredicate(companyId, x => x.Id == personId);

            return Task.FromResult((Person)result);
        }

        public Task LoginSpinUpAsync(int companyId, int personId)
        {
            return Task.CompletedTask;
        }

        public Task<int> GetFailedLoginAttempts(int companyId, int personId)
        {
            return Task.FromResult(
                GetByPredicate(companyId, x => x.Id == personId).FailedLoginAttempts);
        }

        public Task SetFailedLoginAttempts(int companyId, int personId, int count)
        {
            GetByPredicate(companyId, x => x.Id == personId).FailedLoginAttempts = count;

            return Task.CompletedTask;
        }

        public Task LockPerson(int companyId, int personId, bool isLocked, DateTime? lockedDate)
        {
            GetByPredicate(companyId, x => x.Id == personId).IsLocked = isLocked;
            return Task.CompletedTask;
        }

        public Task SavePassword(int companyId, int personId, string passwordHash, string salt, DateTime passwordSetDate)
        {
            var person = GetByPredicate(companyId, x => x.Id == personId);
            person.PwdHashTxt = passwordHash;
            person.PwdSaltTxt = salt;
            person.PwdSetDate = passwordSetDate;

            return Task.CompletedTask;
        }

        private PersonGroup ConvertToGroupData(PersonGroupRef group)
        {
            return new PersonGroup()
            {
                Id = group.Id,
                Name = group.Data.Name,
                TransferBehavior = group.Data.TransferBehavior
            };
        }

        private PersonData ConvertToPersonData(int companyId, PersonRef person)
        {
            if (person == null)
                return null;

            var personData = new PersonData()
            {
                Id = person.Id,
                Name = person.Data.Name,
                DialType = person.Data.DialType,
                TaskChoice = person.Data.TaskChoice,
                AgentType = person.Data.AgentType,
                CallCenterId = _context.CallCenter[person.Data.CallCenter].Id,
                CompanyId = companyId,
                IsLocked = person.Data.Locked,
                PwdHashTxt = PasswordUtility.ComputePasswordHash(person.Data.Password, "Salt"),
                PwdSaltTxt = "Salt",
                PwdSetDate = person.Data.PwdSetDate,
                FailedLoginAttempts = person.Data.FailedLoginAttempts,
                TaskChoicePermissions = person.Data.TaskChoicePermissions,
                IsSSOEnabled = person.Data.IsSSOEnabled
            };

            if (_context.Surveys.ContainsKey(person.Data.AutomaticSurvey))
            {
                personData.AutomaticSurveyId = _context.Surveys[person.Data.AutomaticSurvey].SurveyId;
            }

            return personData;
        }

        public Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode taskChoice)
        {
            return Task.CompletedTask;
        }

        public Task ClearImproperLogoutFlag(int companyId, int personId)
        {
            GetByPredicate(companyId, x => x.Id == personId).ImproperLogout = false;
            return Task.CompletedTask;
        }
        public void SetImproperLogoutFlag(int companyId, int personId)
        {
            GetByPredicate(companyId, x => x.Id == personId).ImproperLogout = true;
        }

        public bool GetImproperLogoutFlag(int companyId, int personId)
        {
            return GetByPredicate(companyId, x => x.Id == personId).ImproperLogout;
        }

        public Task<int[]> GetGroups(int companyId, int personId)
        {
            var person = _context.Persons.Values.Single(x => x.Id == personId);
            var tags = person.Data.MemberOfGroups.Split(",", StringSplitOptions.RemoveEmptyEntries);
            var groups = tags.Select(tag => _context.PersonGroups[tag]).Select(x => x.Id).ToArray();

            return Task.FromResult(groups);
        }

        public Task<PersonGroup> TryGetGroupByName(int companyId, string name)
        {
            return Task.FromResult(_groups.SingleOrDefault(x => x.Name == name));
        }

        public async Task<Person> TryGetActiveWebPersonByNameAsync(int companyId, string name)
        {
            var person = _persons.SingleOrDefault(x => x.Name == name);
            if (person != null && (await _taskQueries.TryGetByPersonIdAsync(0, person.Id))?.IsWebConsole == true)
                return person;
            return null;
        }

        public Task SetPasswordUpdated(int companyId, int personId)
        {
            throw new NotImplementedException();
        }

        public Task SetDialType(int companyId, int personId, DialType dialType)
        {
            return Task.CompletedTask;
        }

        public Task SaveOriginalManualTaskChoice(int companyId, int personId)
        {
            return Task.CompletedTask;
        }

        public Task SynchronizeTaskChoices(int companyId, int personId)
        {
            return Task.CompletedTask;
        }

        public async Task<List<PersonWithTask>> GetPersonsWithTasksByType(int companyId, string companyName, AgentType agentType, bool? isLocked)
        {
            var person = _persons.SingleOrDefault(x => x.AgentType == AgentType.IvrAgent);
            if (person == null)
            {
                return null;
            }
            var task = await _taskQueries.TryGetByPersonIdAsync(0, person.Id);
            return new List<PersonWithTask>()
            {
                new()
                {
                    Task = task,
                    Id = person.Id,
                    CompanyId = person.CompanyId,
                    CompanyName = person.CompanyName,
                    Name = person.Name,
                    FullName = person.FullName,
                    TaskChoice = person.TaskChoice,
                    DialType = person.DialType,
                    CallCenterId = person.CallCenterId,
                    AgentType = person.AgentType,
                    TaskChoicePermissions = person.TaskChoicePermissions,
                    AutomaticSurveyId = person.AutomaticSurveyId,
                    AssignmentsListMode = person.AssignmentsListMode,
                    Location = person.Location,
                    ImproperLogout = person.ImproperLogout,
                    IsSSOEnabled = person.IsSSOEnabled,
                    PasswordNeedsChange = person.PasswordNeedsChange,
                    TaskChoiceOriginal = person.TaskChoiceOriginal,
                    TaskChoicePermissionsOriginal = person.TaskChoicePermissionsOriginal
                }
            };
        }
    }

    public class PersonData : Person
    {
        public int FailedLoginAttempts { get; set; }
    }
}