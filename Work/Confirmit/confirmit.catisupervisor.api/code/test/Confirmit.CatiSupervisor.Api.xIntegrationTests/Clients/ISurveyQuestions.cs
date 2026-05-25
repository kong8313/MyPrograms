using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyQuestions
{
    [Get("/surveys/{projectId}/questions")]
    Task<IEnumerable<SurveyQuestion>> Get(string projectId, [Query] bool onlyIntegerQuestions, [Query] bool onlyQuotasQuestions);
}