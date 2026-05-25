using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISampleStatusSummary
{
    [Get("/callManagement/{projectId}/samplestatussummary")]
    Task<ApiResponse<IEnumerable<SampleStatusSummaryItem>>> GetSampleStatusSummary(string projectId, [Query] int? filterId, [Query] bool excludeFreshSample);
}