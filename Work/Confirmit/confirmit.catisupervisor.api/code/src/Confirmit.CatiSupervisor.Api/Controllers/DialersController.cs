using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using DialerCommon;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [ApiController]
    [Produces("application/json")]
    [Route("[controller]")]
    public class DialersController : ControllerBase
    {
        private readonly DialerService _dialerService;
        private readonly IUserInfoProvider _userInfoProvider;

        public DialersController(DialerService dialerService, IUserInfoProvider userInfoProvider)
        {
            _dialerService = dialerService;
            _userInfoProvider = userInfoProvider;
        }

        [HttpGet("")]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<IEnumerable<Dialer>> GetAllDialers()
        {
            return await _dialerService.GetAllDialersAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<Dialer> GetDialer(int id)
        {
            return await _dialerService.GetDialerAsync(id);
        }

        [HttpPost]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<ActionResult> AddDialer(Dialer dialer)
        {
            if (dialer.Id <= 0)
            {
                return BadRequest("Wrong dialer id");
            }
            
            if (dialer.DialerConfigurationType == null)
            {
                return BadRequest("DialerConfigurationType is not specified");
            }

            var newDialerId = await _dialerService.AddDialerAsync(dialer);
            return CreatedAtAction(nameof(GetDialer), new {id = newDialerId}, newDialerId);
        }

        [HttpPut]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<ActionResult> UpdateDialer([FromBody] Dialer dialer)
        {
            if (dialer.Id <= 0)
            {
                return BadRequest("Wrong dialer id");
            }

            var isSuccessful = await _dialerService.UpdateDialerAsync(dialer);
            if (!isSuccessful)
            {
                return BadRequest($"There are no dialer with id = {dialer.Id}");
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<ActionResult> DeleteDialer([FromRoute] int id)
        {
            var isSuccessful = await _dialerService.DeleteDialerAsync(id);
            if (!isSuccessful)
            {
                return BadRequest($"There are no dialer with id = {id}");
            }

            return NoContent();
        }

        [HttpPut("{id}/status")]
        [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
        public async Task<ActionResult> ChangeDialerAvailability([FromRoute] int id, [FromQuery] bool connected, [FromQuery] bool activated)
        {
            if (id <= 0)
            {
                return BadRequest("Wrong dialer id");
            }

            var isChanged = await _dialerService.ChangeDialerAvailabilityAsync(id, connected, activated);

            return isChanged ? Ok(true) : StatusCode(500, "Dialer availability is not changed");
        }

        [HttpGet("{dialerId}/features")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<DialerFeatures>> GetSupportedFeatures([FromRoute] int dialerId)
        {
            if (dialerId <= 0)
            {
                return BadRequest("Wrong dialer id");
            }
            
            var result = await _dialerService.GetSupportedFeatures(_userInfoProvider.CompanyId, dialerId);
            return Ok(result);
        }
        
        [HttpGet("features")]
        [AuthorizeAnyPolicy(AuthorizePolicies.AccessCatiSupervisorPolicy, AuthorizePolicies.TrustedSubsystemPolicy)]
        public async Task<ActionResult<DialerFeatures>> GetSupportedFeatures()
        {
            var result = await _dialerService.GetSupportedFeatures(_userInfoProvider.CompanyId);
            return Ok(result);
        }
    }
}