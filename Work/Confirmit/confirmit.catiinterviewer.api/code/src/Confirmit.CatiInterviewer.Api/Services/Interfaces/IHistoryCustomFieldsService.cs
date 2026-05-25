using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IHistoryCustomFieldsService
    {
        Task<List<HistoryCustomField>> GetCustomFields(string projectId, int interviewId, int companyId);
    }
}
