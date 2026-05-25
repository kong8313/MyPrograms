using System.Threading.Tasks;
using SendGrid.Helpers.Mail;

namespace InvoicingTransactions.EMail.Interfaces
{
    public interface IEmailClient
    {
        Task SendAsync(SendGridMessage msg);
    }
}
