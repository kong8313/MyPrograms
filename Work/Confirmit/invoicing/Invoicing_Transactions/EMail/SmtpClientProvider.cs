using System.Threading.Tasks;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail.Interfaces;
using SendGrid;

namespace InvoicingTransactions.EMail
{
    public class SmtpClientProvider : ISmtpClientProvider
    {
        private int _getCnt;

        private SendGridClient _client;

        public SmtpClientProvider()
        {
            _client = CreateNewClient();
        }

        private SendGridClient CreateNewClient()
        {
            _getCnt = 0;

            return new SendGridClient(Settings.Default.SendGridApiKey);
        }

        public async Task<SendGridClient> Get()
        {
            if (_getCnt > 0 && _getCnt % 7 == 0)
            {
                await Task.Delay(1000);
            }

            if (_getCnt++ <= 95) return _client;

            _client = CreateNewClient();

            return _client;
        }
    }
}
