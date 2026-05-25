using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ISurveys
    {
        [Get("/surveys/recent")]
        Task<IEnumerable<BvSpUserSurveyListGetEntity>> GetRecent();

        [Get("/surveys/{projectId}")]
        Task<SurveyWithAggregatedData> GetById(string projectId);
        
        [Get("/surveys/{projectId}")]
        Task<IApiResponse> GetByIdInAnotherCompany(string projectId, [Header("caticompany")] string companyId);
        
        [Patch("/surveys/{projectId}")]
        Task<IApiResponse> Patch(string projectId,[Body]PatchSurvey survey);

        [Put("/surveys/{projectId}/dialingmode")]
        Task<IApiResponse> PutSurveyDialingMode(string projectId,[Body]DialingModeData dialingModeData);

        [Get("/surveys")]
        Task<ODataQueryResult<SurveysListItem>> GetSurveysList(
            [AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);

        [Put("/surveys/{projectId}/open")]
        Task<IApiResponse> Open(string projectId, bool ignoreLockState = false);

        [Delete("/surveys/{projectId}/open")]
        Task<IApiResponse> Close(string projectId, bool force, bool ignoreLockState = false);

        [Get("/surveys/{projectId}/notAssignedInterviewers")]
        Task<ODataQueryResult<InterviewersListItem>> GetNotAssignedInterviewers(string projectId,
            [AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);

        [Get("/surveys/{projectId}/notAssignedGroups")]
        Task<ODataQueryResult<PersonGroupInfo>> GetNotAssignedGroups(string projectId,
            [AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);
        
        [Put("/surveys/{projectId}/lock")]
        Task<IApiResponse> Lock(string projectId);

        [Delete("/surveys/{projectId}/lock")]
        Task<IApiResponse> Unlock(string projectId);
    }
}