using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Microsoft.OData.Edm;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.NetCore.Rest.Resource;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessGroupsPolicy)]
    [Produces("application/json")]
    [ApiController]
    [Route("[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly PersonGroupService _personGroupService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IEdmModel _edmModel;

        public GroupsController(IUserInfoProvider userInfoProvider, PersonGroupService personGroupService, IEdmModel edmModel)
        {
            _userInfoProvider = userInfoProvider;
            _personGroupService = personGroupService;
            _edmModel = edmModel;
        }

        [HttpPost]
        public async Task<ActionResult<int>> AddPersonGroup([FromBody] PersonGroup group)
        {
            var companyId = _userInfoProvider.CompanyId;

            var insertedId = await _personGroupService.CreatePersonGroup(companyId, group);
            return Ok(insertedId);
        }

        [HttpGet]
        [ODataParams(MaxTop = 10000)]
        public ActionResult<IEnumerable<PersonGroupInfo>> GetGroupsWithOdataAsync(
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var result = GetGroupsWithTotal(top, skip, orderby, filter);
            if (result?.Result is OkObjectResult okResult && okResult.Value is ODataQueryResult<PersonGroupInfo> resourceCollection)
            {
                return Ok(resourceCollection.Items);
            }

            // Return 204 No Content if result or Value is null
            return NoContent();
        }

        /// <summary>
        /// Duplicates the behavior of "/groups" but returns a data object containing information about the total number of items.
        /// </summary>
        /// <param name="top">The number of items to retrieve.</param>
        /// <param name="skip">The number of items to skip.</param>
        /// <param name="orderby">The ordering criteria for the items.</param>
        /// <param name="filter">The filter criteria to apply to the items.</param>
        /// <returns>
        /// An object of type <see cref="Confirmit.NetCore.Rest.Resource.ODataQueryResult{T}"/> containing the total number of items and an array of <see cref="PersonGroupInfo"/> objects.
        /// </returns>
        [HttpGet("/groupsWithTotal")]
        [ODataParams(MaxTop = 10000)]
        public ActionResult<ODataQueryResult<PersonGroupInfo>> GetGroupsWithTotal(
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var queryResult = _personGroupService.GetPersonGroupsIQueryable();
            var applyQueryResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(applyQueryResult);
        }

        [HttpPut("{groupId}")]
        public async Task<ActionResult> UpdatePersonGroup(int groupId, [FromBody] PersonGroup group)
        {
            var companyId = _userInfoProvider.CompanyId;

            await _personGroupService.UpdatePersonGroup(companyId, groupId, group);
            return NoContent();
        }
    }
}