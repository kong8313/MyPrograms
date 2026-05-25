using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces;

public interface IResponseQueries
{
    
    Task<string> GetCustomFieldFromResponse(string projectId, int interviewId, string fieldName);
        
    Task<Dictionary<string, string>> GetCustomFieldFromCallHistoryLoop(string projectId, int interviewId, List<string> fieldNames);
}