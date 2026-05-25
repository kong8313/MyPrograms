using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class BlacklistService(BlackListQueries blackListQueries, SurveyService surveyService)
{
    public async Task AddNumber(int companyId, string telephoneNumber, string projectId, int interviewId)
    {
        var survey = projectId != null ? await surveyService.TryGet(projectId) : null;
        
        var respId = $" [{interviewId}]";
        var comment = $"Added from {projectId} {survey?.Description}";
        comment = comment.Length + respId.Length > 74 ? comment.Substring(0, 74 - respId.Length) : comment;
        comment += respId;
        
        var normalizedTelephoneNumber = NormalizeTelephoneNumber(telephoneNumber);
        
        using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        var evt = new AddTelephoneNumberToBlacklistViaWsEvent(normalizedTelephoneNumber, projectId, interviewId);
        await blackListQueries.Insert(companyId, normalizedTelephoneNumber, comment);
        evt.Finish();

        transaction.Complete();
    }
    
    private string NormalizeTelephoneNumber(string telephoneNumber)
    {
        return new string(telephoneNumber.Where(char.IsDigit).ToArray());
    }
}