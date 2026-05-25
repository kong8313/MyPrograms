using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [ApiController]
    [Route("extendedstatusesgroup")]
    public class ExtendedStatusesController : ControllerBase
    {
        private readonly IExtendedStatusesQueries _extendedStatusesQueries;
        private readonly IExtendedStatusesGroupQueries _extendedStatusesGroupQueries;

        public ExtendedStatusesController(IExtendedStatusesQueries extendedStatusesQueries, IExtendedStatusesGroupQueries extendedStatusesGroupQueries)
        {
            _extendedStatusesQueries = extendedStatusesQueries;
            _extendedStatusesGroupQueries = extendedStatusesGroupQueries;
        }
        
        /// <summary>
        /// Get all extended status groups
        /// </summary>
        /// <returns></returns>
        [HttpGet("")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
        public async Task<ActionResult<IEnumerable<StateGroup>>> GetStatusGroups()
        {
            var groups = await _extendedStatusesGroupQueries.GetAllGroupsAsync();

            return Ok(groups);
        }

        /// <summary>
        /// Get the default extended status group
        /// </summary>
        /// <returns></returns>
        [HttpGet("default")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
        public async Task<ActionResult<StateGroup>> GetStatusGroup()
        {
            var group = await _extendedStatusesGroupQueries.GetDefaultGroupAsync();

            if (group == null)
                return NotFound();

            return Ok(group);
        }

        /// <summary>
        /// Get the specific extended status group
        /// </summary>
        /// <returns></returns>
        [HttpGet("{groupId}")]
        [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
        public async Task<ActionResult<StateGroup>> GetStatusGroup(int groupId)
        {
            var group = await _extendedStatusesGroupQueries.GetGroupByIdAsync(groupId);

            if (group == null)
                return NotFound();

            return Ok(group);
        }

        /// <summary>
        /// Get all extended statuses for the default state group
        /// </summary>
        /// <returns></returns>
        [HttpGet("default/statuses")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<IEnumerable<State>>> GetStatusesForDefaultGroup()
        {
            var group = await _extendedStatusesGroupQueries.GetDefaultGroupAsync();
            var states = await _extendedStatusesQueries.GetStatusesByGroupIdAsync(group.Id);

            if (states == null)
                return NotFound();

            return Ok(states);
        }
        
        /// <summary>
        /// Get the specific extended status for the default state group
        /// </summary>
        /// <returns></returns>
        [HttpGet("default/statuses/{stateId}")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<State>> GetStatusForDefaultGroupByStateId(int stateId)
        {
            var group = await _extendedStatusesGroupQueries.GetDefaultGroupAsync();
            var state = await _extendedStatusesQueries.GetStatusByGroupIdAndStateIdAsync(group.Id, stateId);

            if (state == null)
                return NotFound();

            return Ok(state);
        }

        /// <summary>
        /// Get all extended statuses for the specific state group
        /// </summary>
        /// <returns></returns>
        [HttpGet("{groupId}/statuses")]
        [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
        public async Task<ActionResult<IEnumerable<State>>> GetStatusesByGroupId(int groupId)
        {
            var states = await _extendedStatusesQueries.GetStatusesByGroupIdAsync(groupId);

            if (states == null)
                return NotFound();

            return Ok(states);
        }

        /// <summary>
        /// Get the specific extended status for the specific state group
        /// </summary>
        /// <returns></returns>
        [HttpGet("{groupId}/statuses/{stateId}")]
        [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
        public async Task<ActionResult<State>> GetStatusByGroupIdAndStateId(int groupId, int stateId)
        {
            var state = await _extendedStatusesQueries.GetStatusByGroupIdAndStateIdAsync(groupId, stateId);

            if (state == null)
                return NotFound();

            return Ok(state);
        }
    }
}
