using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
    [ApiController]
    [Route("[controller]")]
    public class InterviewHistoryController : ControllerBase
    {
        private readonly InterviewHistoryService _interviewHistoryService;

        public InterviewHistoryController(InterviewHistoryService interviewHistoryService)
        {
            _interviewHistoryService = interviewHistoryService;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InterviewHistory>>> GetInterviewHistory(string projectId, int interviewId)
        {
            var interviewHistoryList = await _interviewHistoryService.GetInterviewHistory(projectId, interviewId);
            if (!interviewHistoryList.Any())
            {
                return NotFound();
            }

            return Ok(interviewHistoryList);
        }
    }
}
