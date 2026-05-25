using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model;
using Refit;
using DdiNumber = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model.DdiNumber;
using Dialer = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model.Dialer;
using PersonGroup = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model.PersonGroup;
using Survey = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model.Survey;
using Confirmit.NetCore.Cati.TestFramework.Common;
using Confirmit.NetCore.Rest.Resource;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit
{
    public interface ICatiSupervisorClient
    {
        [Get("/interviewers")]
        Task<Interviewer[]> GetInterviewersAsync(string name);

        [Get("/surveys/{projectId}")]
        Task<Survey> GetSurveyAsync(string projectId);

        [Put("/surveys/{projectId}")]
        Task<Survey> UpdateSurveyAsync(string projectId, Survey survey);

        [Delete("/admin/companies/{id}")]
        Task<HttpResponseMessage> DeinitializeCompanyById([AliasAs("id")] int companyId);

        [Put("/admin/companies/{id}")]
        Task<HttpResponseMessage> InitializeCompanyById([AliasAs("id")] int companyId);

        [Get("/surveys/{projectId}/assignments")]
        Task<ApiResponse<ODataQueryResult<SurveyAssignmentListItem>>> GetAssignments(string projectId);
        
        [Post("/surveys/{projectId}/assignments")]
        Task<HttpResponseMessage> AddAssignments(string projectId, [Body] List<int> personOrGroupIds);

        [Delete("/surveys/{projectId}/assignments")]
        Task<HttpResponseMessage> RemoveAssignments(string projectId, [Body] List<int> personOrGroupIds);
        
        [Put("/surveys/{projectId}/open")]
        Task OpenSurveyAsync([AliasAs("projectId")] string projectId);

        [Delete("/surveys/{projectId}/open")]
        Task CloseSurveyAsync([AliasAs("projectId")] string projectId, bool force);
        
        [Put("/admin/settings/{name}")]
        Task<HttpResponseMessage> SetSetting(string name, [Body(BodySerializationMethod.Serialized)] string value);

        [Get("/dialers")]
        Task<IEnumerable<Dialer>> GetAllDialers();

        [Post("/dialers")]
        Task<HttpResponseMessage> AddDialer(Dialer dialer);

        [Delete("/dialers/{id}")]
        Task<HttpResponseMessage> DeleteDialer(int id);

        [Put("/dialers/{id}/status")]
        Task<HttpResponseMessage> ChangeDialerAvailability(int id, bool connected, bool activated);

        [Get("/resources/ddinumbers")]
        Task<DdiNumber[]> GetAllDdiNumbers();

        [Post("/resources/ddinumbers")]
        Task<HttpResponseMessage> AddDialerDdiNumber(DdiNumber number);

        [Delete("/resources/ddinumbers/{number}")]
        Task<HttpResponseMessage> DeleteDialerDdiNumber(string number);

        [Post("/schedulingscripts")]
        Task<int> CreateSchedulingScript(CreateSchedulingScriptModel model);

        [Post("/transfer/externaltargets")]
        Task<int> InsertExternalTransferTelephoneNumber(ExternalNumber number);

        [Post("/transfer/externaltargets/{id}/assignments")]
        Task<HttpResponseMessage> AddExternalTelepephoneNumberAssignment([AliasAs("id")] int externalTransferTelephoneNumberId, string[] projectIds);

        [Post("/groups")]
        Task<int> AddPersonGroup(PersonGroup group);

        [Get("/groups")]
        Task<PersonGroupInfo[]> GetAllPersonGroups();

        [Put("/groups/{groupId}")]
        Task<int> UpdatePersonGroup([AliasAs("groupId")] int groupId, PersonGroup group);

        [Post("/interviewers/{id}/parentgroups")]
        Task<HttpResponseMessage> SetPersonParentGroup([AliasAs("id")] int id, [Body] int[] groups);
        
        [Post("/call-centers")]
        Task<CallCenterInfo> CreateCallCenter(NewCallCenterModel newCallCenterModel);
    }
}
