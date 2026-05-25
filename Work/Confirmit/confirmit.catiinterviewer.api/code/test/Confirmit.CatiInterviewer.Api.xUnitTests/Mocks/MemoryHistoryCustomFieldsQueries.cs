using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryHistoryCustomFieldsQueries : IHistoryCustomFieldsQueries
    {
        public Task<List<HistoryCustomField>> GetActiveCustomFieldsAsync(int companyId)
        {
            return Task.FromResult(new List<HistoryCustomField>());
        }
    }
}
