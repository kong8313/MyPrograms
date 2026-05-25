using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ISearchableFieldsQueries
    {
        Task<List<string>> GetEnabledSystemFields(int companyId, int surveyId);
        Task<IEnumerable<string>> GetEnabledFieldsToFilterDataTable(int companyId, int surveyId);
        Task<IEnumerable<string>> GetEnabledVariableFields(int companyId, int surveyId);
    }
}
