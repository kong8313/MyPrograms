using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [Route("[controller]")]
    [ApiController]
    public class AsyncOperationsController : ControllerBase
    {
        private readonly AsyncOperationService _asyncOperationService;

        public AsyncOperationsController(AsyncOperationService asyncOperationService)
        {
            _asyncOperationService = asyncOperationService;
        }

        [HttpGet("{operationId}")]
        public async Task<IActionResult> GetAsyncOperation([FromRoute] int operationId)
        {
            var operation = await _asyncOperationService.GetAsyncOperation(operationId);
            return Ok(operation);
        }
    }
}
