using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.CatiSupervisor.Api.Models;
using Confirmit.CatiSupervisor.Api.Services;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class GlobalSearchController : ControllerBase
    {
        private readonly IGlobalSearchService _globalSearchService;
        private IUserInfoProvider _userInfoProvider;
        private readonly ICallCentersProvider _callCentersProvider;

        public GlobalSearchController(IGlobalSearchService globalSearchService, IUserInfoProvider userInfoProvider, ICallCentersProvider callCentersProvider)
        {
            _globalSearchService = globalSearchService;
            _userInfoProvider = userInfoProvider;
            _callCentersProvider = callCentersProvider;
        }

        /// <summary>
        /// Performs a global search across surveys, interviewers, groups, scheduling scripts, and extended statuses
        /// </summary>
        /// <param name="searchText">Search query (minimum 2 characters)</param>
        /// <returns>Search results grouped by type</returns>
        [HttpGet]
        public async Task<ActionResult<GlobalSearchResultsDto>> Search([FromQuery] string searchText)
        {
            var companyId = _userInfoProvider.CompanyId;
            var userName = _userInfoProvider.UserName;
            var callCenter = await _callCentersProvider.GetCurrent();
            if (string.IsNullOrWhiteSpace(searchText) || searchText.Length < 2)
            {
                return BadRequest("Search query must be at least 2 characters long");
            }
            
            var results = await _globalSearchService.SearchAsync(companyId, userName, callCenter.Id, searchText);
            return Ok(results);
        }
    }
}