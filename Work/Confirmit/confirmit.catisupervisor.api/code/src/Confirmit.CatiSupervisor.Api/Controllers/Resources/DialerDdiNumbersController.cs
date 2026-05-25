using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Resources;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Resources
{
    [Authorize(Policy = AuthorizePolicies.AccessDialersPolicy)]
    [Route("resources/ddinumbers")]
    public class DialerDdiNumbersController : ControllerBase
    {
        private readonly DialerDdiNumbersService _dialerDdiNumbersService;

        public DialerDdiNumbersController(
            DialerDdiNumbersService dialerDdiNumbersService)
        {
            _dialerDdiNumbersService = dialerDdiNumbersService;
        }

        [HttpGet]
        public async Task<ActionResult<DdiNumberModel[]>> GetAll()
        {
            var numbers = await _dialerDdiNumbersService.GetAllAsync();

            return Ok(numbers.Select(x => new DdiNumberModel(x)).ToArray());
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DdiNumberModel ddi)
        {
            await _dialerDdiNumbersService.InsertAsync(ddi.ToModel());

            return Ok();
        }

        [HttpDelete("{telephoneNumber}")]
        public async Task<ActionResult> Delete(string telephoneNumber)
        {
            await _dialerDdiNumbersService.DeleteAsync(telephoneNumber);

            return Ok();
        }
    }
}
