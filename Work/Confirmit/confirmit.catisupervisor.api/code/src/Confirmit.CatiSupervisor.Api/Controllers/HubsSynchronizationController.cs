using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    /// <summary>
    /// Controller for managing CATI hub synchronization settings and status
    /// </summary>
    [AuthorizeAnyPolicy(AuthorizePolicies.AccessCatiAdministratePolicy)]
    [Route("[controller]")]
    [ApiController]
    [SwaggerTag("Manages CATI hub data synchronization settings and status")]
    public class HubsSynchronizationController(HubsSynchronizationService hubSynchronizationService, IUserInfoProvider userInfoProvider, IEdmModel edmModel) : ControllerBase
    {
        /// <summary>
        /// Retrieves a paginated list of hubs with their synchronization settings
        /// </summary>
        /// <param name="top">The maximum number of items to return</param>
        /// <param name="skip">The number of items to skip</param>
        /// <param name="orderby">Order the items by certain fields in ascending or descending order</param>
        /// <param name="filter">Filter the items using OData filter syntax</param>
        /// <returns>Paginated list of synchronized hubs with their settings</returns>
        /// <response code="200">Returns the list of synchronized hubs</response>
        /// <response code="400">If the request is invalid</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="403">If the user doesn't have permission</response>
        [HttpGet("")]
        [ODataParams(MaxTop = 10000)]
        [ProducesResponseType(typeof(ODataQueryResult<SynchronizedHubDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [SwaggerOperation(
            Summary = "Gets hubs with synchronization settings",
            Description = "Retrieves a paginated list of hubs with their CATI data synchronization settings and status"
        )]
        public async Task<ActionResult<ODataQueryResult<SynchronizedHubDto>>> GetHubsWithSynchronization(
            [FromQuery(Name = "$top"), SwaggerParameter("Maximum number of items to return")] int top,
            [FromQuery(Name = "$skip"), SwaggerParameter("Number of items to skip")] int skip,
            [FromQuery(Name = "$orderby"), SwaggerParameter("Order by property name")] string orderby,
            [FromQuery(Name = "$filter"), SwaggerParameter("Filter criteria")] string filter)
        {
            var companyId = userInfoProvider.CompanyId;

            var result = await hubSynchronizationService
                .GetSynchronizedHubs(companyId, Request, edmModel);

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a list of hubs that are not yet configured for CATI data synchronization
        /// </summary>
        /// <param name="searchText">Optional search text to filter hubs by name</param>
        /// <returns>List of hubs not configured for synchronization</returns>
        /// <response code="200">Returns the list of non-synchronized hubs</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="403">If the user doesn't have permission</response>
        [HttpGet("notsynced")]
        [ProducesResponseType(typeof(IEnumerable<NotSynchronizedHubDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [SwaggerOperation(
            Summary = "Gets hubs without synchronization",
            Description = "Retrieves a list of hubs that are not yet configured for CATI data synchronization"
        )]
        public async Task<ActionResult<IEnumerable<NotSynchronizedHubDto>>> GetHubsWithoutSynchronization(
            [FromQuery, SwaggerParameter("Search text to filter hubs by name")] string searchText)
        {
                var companyId = userInfoProvider.CompanyId;
                var hubsWithSynchronization = await hubSynchronizationService.GetCatiHubsWithSynchronization(companyId);
                var hubsNotSynced = await hubSynchronizationService.GetHubsData(companyId, hubsWithSynchronization, searchText, true);
                
                return Ok(hubsNotSynced.Select(x => new NotSynchronizedHubDto() {HubId = x.HubId, HubName = x.Name}));
        }
        
        /// <summary>
        /// Adds a new hub for CATI data synchronization
        /// </summary>
        /// <param name="hubSynchronizationDto">Hub synchronization settings</param>
        /// <returns>The ID of the newly configured hub</returns>
        /// <response code="200">Returns the ID of the configured hub</response>
        /// <response code="400">If the request is invalid or the hub is already configured</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="403">If the user doesn't have permission</response>
        [HttpPost]
        [Route("")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [SwaggerOperation(
            Summary = "Adds a hub for CATI data synchronization",
            Description = "Configures a new hub for CATI data synchronization with the specified settings"
        )]
        public async Task<ActionResult<int>> AddHubForCatiDataSynchronization(
            [FromBody, SwaggerRequestBody("Hub synchronization settings", Required = true)] HubSynchronizationDto hubSynchronizationDto)
        {
            var companyId = userInfoProvider.CompanyId;
            
            var hubId = await hubSynchronizationService.AddHubForSynchronization(companyId, hubSynchronizationDto);
            return Ok(hubId);
        }
        
        /// <summary>
        /// Updates the synchronization settings for a specific hub
        /// </summary>
        /// <param name="hubId">The ID of the hub to update</param>
        /// <param name="hubSynchronizationDto">Updated hub synchronization settings</param>
        /// <returns>No content if successful</returns>
        /// <response code="200">If the update was successful</response>
        /// <response code="400">If the request is invalid</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="403">If the user doesn't have permission</response>
        [HttpPatch]
        [Route("{hubId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [SwaggerOperation(
            Summary = "Updates hub synchronization settings",
            Description = "Updates the CATI data synchronization settings for a specific hub"
        )]
        public async Task<ActionResult> ChangeHubSynchronizationSettings(
            [FromRoute, SwaggerParameter("The ID of the hub to update", Required = true)] int hubId, 
            [FromBody, SwaggerRequestBody("Updated hub synchronization settings", Required = true)] HubSynchronizationDto hubSynchronizationDto)
        {
            var companyId = userInfoProvider.CompanyId;
            await hubSynchronizationService.UpdateHubSynchronizationSettings(companyId, hubId, hubSynchronizationDto);

            return Ok();
        }
        
        /// <summary>
        /// Removes a hub from CATI data synchronization
        /// </summary>
        /// <param name="hubId">The ID of the hub to remove from synchronization</param>
        /// <returns>No content if successful</returns>
        /// <response code="200">If the removal was successful</response>
        /// <response code="400">If the request is invalid</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="403">If the user doesn't have permission</response>
        [HttpDelete]
        [Route("{hubId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [SwaggerOperation(
            Summary = "Removes a hub from synchronization",
            Description = "Removes a hub from CATI data synchronization configuration"
        )]
        public async Task<ActionResult> RemoveHubFromSynchronization(
            [FromRoute, SwaggerParameter("The ID of the hub to remove from synchronization", Required = true)] int hubId)
        {
            var companyId = userInfoProvider.CompanyId;
            await hubSynchronizationService.RemoveHubFromSynchronization(companyId, hubId);

            return Ok();
        }
    }
}
