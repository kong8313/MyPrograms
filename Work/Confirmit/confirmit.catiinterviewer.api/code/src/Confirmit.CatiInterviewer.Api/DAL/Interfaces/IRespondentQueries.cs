using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces;

public interface IRespondentQueries
{
    Task<List<string>> GetRespondentTableColumns(string projectId);

    Task<Dictionary<string, object>> GetRespondentVariables(string projectId, int respId, IEnumerable<string> columnNames);
    Task<Dictionary<string, string>> GetCustomFieldsFromRespondentBatch(string projectId, int interviewId, List<string> fieldNames);
}