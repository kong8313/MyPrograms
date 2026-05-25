using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class MemoryRespondentQueries : IRespondentQueries
{
    private List<string> _respondentColumns = new List<string>();
    private Dictionary<int, Dictionary<string, object>> _respondentVariables = new Dictionary<int, Dictionary<string, object>>();

    public async Task<List<string>> GetRespondentTableColumns(string projectId)
    {
        return _respondentColumns;
    }

    public async Task<Dictionary<string, object>> GetRespondentVariables(string projectId, int respId, IEnumerable<string> columnNames)
    {
        return _respondentVariables.ContainsKey(respId) ? _respondentVariables[respId] : new Dictionary<string, object>();
    }

    public Task<Dictionary<string, string>> GetCustomFieldsFromRespondentBatch(string projectId, int interviewId, List<string> fieldNames)
    {
        throw new System.NotImplementedException();
    }

    public void InitRespondentColumns(List<string> respondentColumns)
    {
        _respondentColumns = respondentColumns;
    }

    public void InitRespondentVariables(int respId, Dictionary<string, object> respondentVariables)
    {
        _respondentVariables.Add(respId, respondentVariables);
    }
}