using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISearchableFields
{
    [Get("/surveys/{projectId}/searchablefields")]
    Task<ApiResponse<IEnumerable<SearchableFieldForSelection>>> Get(string projectId);

    [Put("/surveys/{projectId}/searchablefields")]
    Task<IApiResponse> Update(string projectId, SearchableFieldForSelectionUpdateModel[] parameters);
}