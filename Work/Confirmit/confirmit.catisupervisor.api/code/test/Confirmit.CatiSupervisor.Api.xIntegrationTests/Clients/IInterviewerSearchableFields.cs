using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IInterviewerSearchableFields
{
    [Get("/surveys/{projectId}/interviewersearchablefields")]
    Task<ApiResponse<IEnumerable<InterviewerSearchableFieldForSelection>>> Get(string projectId);

    [Put("/surveys/{projectId}/interviewersearchablefields")]
    Task<IApiResponse> Update(string projectId, InterviewerSearchableFieldForSelectionUpdateModel[] parameters);
}