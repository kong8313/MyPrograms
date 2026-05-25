using System.Net.Mail;
using System.Threading.Tasks;
using AuthoringService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices
{
    public interface IAuthoringService
    {
        Task SendMail(string[] addressesTo, string addressBcc, string messageSubject, string messageBody, AttachmentCollection messageAttachments);

        Task UpdateQuotaList(string projectId, string quotaName, QuotaList quotaList);
        
        Task SynchronizeQuota(string projectId, string quotaName);

        Task<QuotaList> GetQuotaList(string projectId, string quotaName);
    }
}