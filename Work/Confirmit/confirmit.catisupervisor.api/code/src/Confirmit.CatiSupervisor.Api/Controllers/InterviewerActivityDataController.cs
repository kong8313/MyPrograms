using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
    [ApiController]
    [Route("[controller]")]
    public class InterviewerActivityDataController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ITaskQueries _taskQueries;

        public InterviewerActivityDataController(IUserInfoProvider userInfoProvider,
            ITaskQueries taskQueries)
        {
            _userInfoProvider = userInfoProvider;
            _taskQueries = taskQueries;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InterviewerActivityData>> GetInterviewerActivityData(int id)
        {
            var companyId = _userInfoProvider.CompanyId;
            var interviewerActivityData = await _taskQueries.GetInterviewerActivityData(companyId, id);
            if (interviewerActivityData == null)
            {
                return NotFound();
            }

            return Ok(interviewerActivityData);
        }
    }
}
