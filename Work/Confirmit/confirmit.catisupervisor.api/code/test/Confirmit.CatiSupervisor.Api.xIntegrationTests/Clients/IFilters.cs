using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IFilters
{
    [Get("/callManagement/{projectId}/filters")]
    Task<ApiResponse<IEnumerable<FiltersListItem>>> GetFilters(string projectId, [Query] bool includeSiteWide, [Query] QueryType? mode = null);

    [Get("/callmanagement/{projectId}/shifttypes")]
    Task<IEnumerable<ShiftTypeItem>> GetSurveyShiftTypes(string projectId);
}
