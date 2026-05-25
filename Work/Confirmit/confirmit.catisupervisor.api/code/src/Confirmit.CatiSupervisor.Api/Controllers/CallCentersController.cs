using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
    [ApiController]
    [Route("call-centers")]
    public class CallCentersController : ControllerBase
    {
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly SupervisorService _supervisorService;
        private readonly IUserInfoProvider _userInfoProvider;

        public CallCentersController(ICallCentersProvider callCentersProvider, SupervisorService supervisorService, IUserInfoProvider userInfoProvider)
        {
            _callCentersProvider = callCentersProvider;
            _supervisorService = supervisorService;
            _userInfoProvider = userInfoProvider;
        }

        [HttpGet("current")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<BvCallCenterWithDialerIds>> GetCurrent()
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            return Ok(callCenter);
        }

        [HttpGet("")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<BvCallCenterWithDialerIds>> GetAll()
        {
            var callCenters = await _callCentersProvider.GetAll();
            return Ok(callCenters);
        }

        [HttpPut("current")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> UpdateActiveSupervisorCurrentCallCenter()
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            await _supervisorService.UpdateActiveSuperisorCallCenter(callCenter.Id);
            return Ok();
        }
                
        [HttpPost("")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<ActionResult<BvCallCenterWithDialerIds>> CreateCallCenter(NewCallCenterModel newCallCenter)
        {
            var callCenter = await _callCentersProvider.CreateCallCenter(newCallCenter);
            return Created((string)null, callCenter);
        }

        [HttpPut("{callCenterId}/assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<ActionResult> AssignCurrentUserToCallCenter(int callCenterId)
        {
            await _callCentersProvider.AssignUserToCallCenter(_userInfoProvider.UserName, callCenterId);
            return Ok();
        }
    }
}
