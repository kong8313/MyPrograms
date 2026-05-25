using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InvoicingTransactions.EMail.Interfaces;
using SendGrid.Helpers.Mail;

namespace InvoicesGeneration.Test.Tools
{
    public class TestEmailClient : IEmailClient
    {
        public List<TestMailMessage> MessagesToSend = new();

        private readonly IEmailLogProvider _logProvider;

        public TestEmailClient(IEmailLogProvider logProvider)
        {
            _logProvider = logProvider;
        }

        public async Task SendAsync(SendGridMessage msg)
        {
            var to = string.Join(",", msg.Personalizations[0].Tos.Select(x => x.Email));
            var testMsg = new TestMailMessage(msg.From.Email, to, msg.Subject, msg.PlainTextContent, msg.Attachments[0].Filename, msg.Attachments.Count);

            MessagesToSend.Add(testMsg);
            _logProvider.LogInfo(string.Empty, string.Empty, "Message sent");
            await Task.Delay(1);
        }
    }
}
