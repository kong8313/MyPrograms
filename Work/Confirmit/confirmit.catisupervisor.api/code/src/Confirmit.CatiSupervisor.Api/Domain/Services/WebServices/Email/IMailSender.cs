using System.Net.Mail;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email
{
    public interface IMailSender
    {
        Task SendMail(MailMessage message);
    }
}
