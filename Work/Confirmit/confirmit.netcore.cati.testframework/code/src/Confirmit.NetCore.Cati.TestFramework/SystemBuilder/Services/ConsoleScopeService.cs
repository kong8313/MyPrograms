using System;
using System.Collections.Generic;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class ConsoleScopeService : IDisposable
    {
        private readonly CatiWebServices _catiWebServices;

        public ConsoleScopeService(CatiWebServices catiWebServices)
        {
            _catiWebServices = catiWebServices;
        }

        private readonly List<(int companyId, int personId)> _persons = new List<(int, int)>();

        public void AddLoggedInPerson(int companyId, int personId)
        {
            _persons.Add((companyId, personId));
        }

        public void Dispose()
        {
            foreach (var (companyId, personId) in _persons)
            {
                try
                {
                    _catiWebServices.GetMultimodeSupervisorService(companyId)
                        .TerminateTaskByPersonAsync(personId, null);
                }
                catch
                {
                    // ignored
                }
            }
        }
    }
}