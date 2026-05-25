using System.Threading.Tasks;
using SendGrid;

namespace InvoicingTransactions.EMail.Interfaces
{
    public interface ISmtpClientProvider
    {
        Task<SendGridClient> Get();
    }
}
