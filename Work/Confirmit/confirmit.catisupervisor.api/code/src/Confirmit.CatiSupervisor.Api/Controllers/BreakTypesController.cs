using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Feedback;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
    [ApiController]
    [Route("resources/[controller]")]
    public class BreakTypesController : ControllerBase
    {
        private readonly ILogger<BreakTypesController> _logger;
        private readonly IBreakTypesService _breakTypesService;

        public BreakTypesController(IBreakTypesService breakTypesService, ILogger<BreakTypesController> logger)
        {
            _logger = logger;
            _breakTypesService = breakTypesService;
        }

        [HttpPost("")]
        public async Task<ActionResult> AddBreakType(BvBreakType data)
        {
            await _breakTypesService.AddBreakTypeAsync(data);
            return Ok();
        }
        [HttpGet("")]
        public async Task<ActionResult<List<BvBreakType>>> GetAllBreakTypes()
        {
            var data = await _breakTypesService.GetAllBreakTypesAsync();
            return Ok(data);
        }
    }
}
