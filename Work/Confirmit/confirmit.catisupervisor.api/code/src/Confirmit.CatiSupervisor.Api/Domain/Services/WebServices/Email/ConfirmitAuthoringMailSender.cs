using System;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email
{
    public class ConfirmitAuthoringMailSender : IMailSender
    {
        private readonly IAuthoringService _authoringService;
        private readonly ILogger<ConfirmitAuthoringMailSender> _logger;

        public ConfirmitAuthoringMailSender(
            IAuthoringService authoringService, 
            ILogger<ConfirmitAuthoringMailSender> logger)
        {
            _authoringService = authoringService;
            _logger = logger;
        }

        private void CheckMessage(MailMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if ((message.To == null || message.To.Count == 0) && (message.Bcc == null || message.Bcc.Count == 0))
            {
                throw new ArgumentException("Email was not sent. To or BCC should contain valid emails.");
            }

            if (string.IsNullOrEmpty(message.Subject))
            {
                throw new ArgumentNullException(nameof(message.Subject));
            }

            if (string.IsNullOrEmpty(message.Body))
            {
                throw new ArgumentNullException(nameof(message.Body));
            }
        }

        public async Task SendMail(MailMessage message)
        {
            CheckMessage(message);
            await _authoringService.SendMail(
                message.To.Select(a => a.ToString()).ToArray(),
                message.Bcc.Count > 0 ? message.Bcc.ToString() : null,
                message.Subject,
                message.Body,
                message.Attachments);

            _logger.LogTrace(
                "Email '{message}' has been successfully sent",
                message);
        }
    }
}