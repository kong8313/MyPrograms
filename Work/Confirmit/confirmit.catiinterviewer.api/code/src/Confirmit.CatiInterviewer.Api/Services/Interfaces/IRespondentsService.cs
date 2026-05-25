using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IRespondentsService
    {
        Task<string> GetRespondentLanguageValue(int companyId, string projectId, int id);
        Task<string> GetRespondentVariableValue(string projectId, int id, string variable);
        Task<int?> AddRespondent(string projectId, Respondent respondent);
    }
}
