using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Feedback;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly IFeedbackMessageComposer _feedbackMessageComposer;
        private readonly IMailSender _mailSender;

        public NotificationController(IMailSender mailSender, IFeedbackMessageComposer feedbackMessageComposer)
        {
            _mailSender = mailSender;
            _feedbackMessageComposer = feedbackMessageComposer;
        }

        [HttpPost("feedback")]
        public async Task<IActionResult> SendFeedback([FromBody]Feedback feedback)
        {
            var message = _feedbackMessageComposer.GetMailMessage(feedback);
            await _mailSender.SendMail(message);
            return Ok(true);
        }
    }
}
