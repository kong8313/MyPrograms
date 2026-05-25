using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IHistoryCustomFieldsQueries
    {
        Task<List<HistoryCustomField>> GetActiveCustomFieldsAsync(int companyId);
    }
}
