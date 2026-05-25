using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class SupervisorService
    {
        private readonly SupervisorQueries _supervisorQueries;
        private readonly IUserInfoProvider _userInfoProvider;

        public SupervisorService(SupervisorQueries supervisorQueries, IUserInfoProvider userInfoProvider)
        {
            _userInfoProvider = userInfoProvider;
            _supervisorQueries = supervisorQueries;
        }

        public async Task<List<ActiveSupervisorInfo>> GetActiveSupervisors(int companyId)
        {
            return await _supervisorQueries.GetActiveSupervisors(companyId);
        }

        public async Task AddActiveSupervisor(int companyId, string userName)
        {
            await _supervisorQueries.AddActiveSupervisor(companyId, userName);
        }

        public async Task UpdateActiveSuperisorCallCenter(int callCenterId)
        {
            await _supervisorQueries.UpdateActiveSuperisorCallCenter(_userInfoProvider.CompanyId, _userInfoProvider.UserName, callCenterId);
        }

        public async Task RemoveActiveSupervisor(int companyId, string userName)
        {
            await _supervisorQueries.RemoveActiveSupervisor(companyId, userName);
        }
    }
}
