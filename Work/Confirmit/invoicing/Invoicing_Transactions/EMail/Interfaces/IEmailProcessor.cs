using System.Threading.Tasks;
using System.Windows.Forms;

namespace InvoicingTransactions.EMail.Interfaces
{
    public interface IEmailProcessor
    {
        Task<bool> ProcessEmails(string from, ProgressBar ctlProgress);
    }
}
