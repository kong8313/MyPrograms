using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IInterviewers
    {
        [Get("/interviewers")]
        Task<GetInterviewerModel[]> GetAllInterviewers(string name);
        
        [Get("/interviewers/odata")]
        Task<ODataQueryResult<InterviewersListItem>> GetInterviewersWithOdata(
            [AliasAs("$top")] int top, 
            [AliasAs("$skip")] int skip, 
            [AliasAs("$orderby")] string orderby, 
            [AliasAs("$filter")] string filter);

        [Get("/interviewers/{id}")]
        Task<GetInterviewerModel> GetInterviewer(int id);

        [Post("/interviewers")]
        Task<HttpResponseMessage> CreateInterviewer(CreateInterviewerModel interviewer);
    }    
}