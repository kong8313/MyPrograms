using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Authorization;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IPerformanceMetricsApi
{
    [Get("/consoles/current/performancemetrics")]
    Task<InterviewerPerformanceMetrics> GetPerformanceMetrics([FromQuery] int? surveyId, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null); 
}