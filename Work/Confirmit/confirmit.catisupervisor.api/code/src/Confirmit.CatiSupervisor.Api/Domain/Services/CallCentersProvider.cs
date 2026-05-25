using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class CallCentersProvider : ICallCentersProvider
    {
        private readonly CatiDatabaseContext _context;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ITimezoneService _timezoneService;
        private readonly CallCenterQueries _callCenterQueries;

        public CallCentersProvider(CatiDatabaseContext context, 
            IUserInfoProvider userInfoProvider,
            ITimezoneService timezoneService,
            CallCenterQueries callCenterQueries)
        {
            _context = context;
            _userInfoProvider = userInfoProvider;
            _timezoneService = timezoneService;
            _callCenterQueries = callCenterQueries;
        }

        public async Task<CallCenter> GetCurrent()
        {
            var callCenter = ConvertToCallCenter(await GetCurrentCallCenter());

            var companyId = _userInfoProvider.CompanyId;
            var timeSpan = await _timezoneService.GetDifferenceFromUtc(companyId, callCenter.LocalTimezoneId);
            callCenter.TimeZoneUtcBiasMinutes = Convert.ToInt32(timeSpan.TotalMinutes);

            return callCenter;
        }

        public async Task<List<BvCallCenterWithDialerIds>> GetCallCentersForCurrentUser()
        {
            if (_userInfoProvider.IsCatiAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseCallCenter))
            {
                return await GetAll();

            }

            return new List<BvCallCenterWithDialerIds>() { await GetCurrentCallCenter() };
        }

        public async Task<List<BvCallCenterWithDialerIds>> GetAll()
        {
            var companyId = _userInfoProvider.CompanyId;
            return await GetAll(companyId);
        }

        public async Task<List<BvCallCenterWithDialerIds>> GetAll(int companyId)
        {
            var result = new List<BvCallCenterWithDialerIds>();

            var bvCallCenters = await _context.BvCallCenter.ToListAsync();
            foreach (var bvCallCenter in bvCallCenters)
            {
                var dialerIds = await _callCenterQueries.GetDialerIdsForCallCenter(companyId, bvCallCenter.Id);
                result.Add(new BvCallCenterWithDialerIds(bvCallCenter, dialerIds));
            }
            return result;
        }

        public async Task<List<string>> GetNamesByIds(IEnumerable<int> ids)
        {
           return await _context.BvCallCenter.Where(x => ids.Contains(x.Id)).Select(x=>x.Name).ToListAsync();
        }

        public int GetCallCentersCount()
        {
            return _context.BvCallCenter.Count();
        }

        public async Task<bool> HidePii()
        {
            var currentCallCenter = await GetCurrent();
            return currentCallCenter.HidePii;
        }

        public async Task<int> GetDefaultCallCenterTimezoneId()
        {
            return (await GetAll()).Single(callCenter => callCenter.IsDefault).LocalTimezoneId;
        }
        
        public async Task<BvCallCenter> CreateCallCenter(NewCallCenterModel callCenter)
        {
            var timeZone = await _timezoneService.GetTimeZone( _userInfoProvider.CompanyId, callCenter.LocalTimezoneId);
            
            var bvCallCenter = new BvCallCenter {
                Name = callCenter.Name,
                Description = callCenter.Description,
                DialerId = callCenter.DialerId,
                IsDefault = false,
                CanBeDeleted = false,
                LocalTimezoneId = timeZone.Id,
                HidePii = callCenter.HidePii
            };
            await _context.BvCallCenter.AddAsync(bvCallCenter);
            await _context.SaveChangesAsync();
            
            return bvCallCenter;
        }
        
        private async Task<BvCallCenterWithDialerIds> GetCurrentCallCenter()
        {
            var dbAssignment = await _context.BvSupervisorAssignment.FirstOrDefaultAsync(x => x.Name == _userInfoProvider.UserName);
            BvCallCenter result;
            if (dbAssignment != null)
            {
                result = await _context.BvCallCenter.FirstOrDefaultAsync(x => x.Id == dbAssignment.CallCenterId);
            } else
            {
                result = await _context.BvCallCenter.FirstOrDefaultAsync(x => x.IsDefault);
            }

            var dialerIds = await _callCenterQueries.GetDialerIdsForCallCenter(_userInfoProvider.CompanyId, result.Id);
            return new BvCallCenterWithDialerIds(result, dialerIds);
        }

        public async Task AssignUserToCallCenter(string userName, int callCenterId)
        {
            var callCenterExists = await _context.BvCallCenter.AnyAsync(x => x.Id == callCenterId);
            if (!callCenterExists)
            {
                throw new ApiException(HttpStatusCode.NotFound, $"Call center with id {callCenterId} not found.");
            }

            var assignment = await _context.BvSupervisorAssignment.FirstOrDefaultAsync(x => x.Name == userName);
            if (assignment != null)
            {
                assignment.CallCenterId = callCenterId;
                _context.BvSupervisorAssignment.Update(assignment);
            }
            else
            {
                await _context.BvSupervisorAssignment.AddAsync(new BvSupervisorAssignment
                {
                    Name = userName,
                    CallCenterId = callCenterId
                });
            }

            await _context.SaveChangesAsync();
        }

        private CallCenter ConvertToCallCenter(BvCallCenterWithDialerIds bvCallCenter)
        {
            return new CallCenter()
            {
                Id = bvCallCenter.Id,
                CanBeDeleted = bvCallCenter.CanBeDeleted,
                Description = bvCallCenter.Description,
                DialerId = bvCallCenter.DialerId,
                IsDefault = bvCallCenter.IsDefault,
                LocalTimezoneId = bvCallCenter.LocalTimezoneId,
                HidePii = bvCallCenter.HidePii,
                Name = bvCallCenter.Name,
                DialerIds = bvCallCenter.DialerIds,
            };
        }
    }

    public interface ICallCentersProvider
    {
        Task<CallCenter> GetCurrent();
        Task<List<BvCallCenterWithDialerIds>> GetCallCentersForCurrentUser();
        Task<List<BvCallCenterWithDialerIds>> GetAll();
        Task<List<BvCallCenterWithDialerIds>> GetAll(int companyId);
        Task<List<string>> GetNamesByIds(IEnumerable<int> ids);
        int GetCallCentersCount();
        Task<bool> HidePii();
        Task<int> GetDefaultCallCenterTimezoneId();
        Task<BvCallCenter> CreateCallCenter(NewCallCenterModel callCenter);
        Task AssignUserToCallCenter(string userName, int callCenterId);
    }
}
