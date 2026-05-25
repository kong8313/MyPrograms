using System;
using System.Threading.Tasks;
using InvoicingTransactions.EMail.Interfaces;
using SendGrid.Helpers.Mail;

namespace InvoicingTransactions.EMail
{
    public class EmailClient : IEmailClient
    {
        private readonly ISmtpClientProvider _smtpClientProvider;

        public EmailClient(ISmtpClientProvider smtpClientProvider)
        {
            _smtpClientProvider = smtpClientProvider;
        }

        public async Task SendAsync(SendGridMessage msg)
        {
            /*var client = await _smtpClientProvider.Get();
            var response = await client.SendEmailAsync(msg);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("SendGrid has returned not success status code");
            }*/
        }
    }
}
