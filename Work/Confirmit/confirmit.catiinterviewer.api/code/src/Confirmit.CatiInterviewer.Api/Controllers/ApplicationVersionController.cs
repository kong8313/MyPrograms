using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class ApplicationVersionController : ControllerBase
    {
        private readonly IConfigurationService _configurationService;

        public ApplicationVersionController(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        [Route("consoles/client/version")]
        [HttpPut]
        [SwaggerResponse(200, "Ok")]
        public IActionResult SetCatiInterviewerClientVersion([FromBody]string version)
        {
            _configurationService.SetClientVersion(AppType.CatiInterviewerClient, version);

            return Ok();
        }
    }
}