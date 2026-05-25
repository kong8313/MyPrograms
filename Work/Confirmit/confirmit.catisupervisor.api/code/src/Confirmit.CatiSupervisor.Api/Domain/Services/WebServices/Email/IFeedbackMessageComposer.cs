using System.Net.Mail;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Feedback;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email
{
    public interface IFeedbackMessageComposer
    {
        MailMessage GetMailMessage(Feedback entity);
    }
}