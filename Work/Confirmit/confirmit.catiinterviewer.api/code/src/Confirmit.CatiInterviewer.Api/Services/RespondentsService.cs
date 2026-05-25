using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class RespondentsService : IRespondentsService
    {
        private readonly RefitRetryCaller _refitRetryCaller;
        private readonly IRespondentsServiceClient _respondentsServiceClient;
        private readonly IToggleSettingsProvider _toggleSettingsProvider;
        private readonly ISurveyQueries _surveyQueries;
        private readonly ILogger<RespondentsService> _logger;

        public RespondentsService(RefitRetryCaller refitRetryCaller,
            IRespondentsServiceClient respondentsServiceClient, 
            IToggleSettingsProvider toggleSettingsProvider, 
            ISurveyQueries surveyQueries, 
            ILogger<RespondentsService> logger)
        {
            _refitRetryCaller = refitRetryCaller;
            _respondentsServiceClient = respondentsServiceClient;
            _toggleSettingsProvider = toggleSettingsProvider;
            _surveyQueries = surveyQueries;
            _logger = logger;
        }

        public async Task<Respondent> GetRespondent(string projectId, int id, string variable)
        {
            try
            {
                var respondent = (
                    await _refitRetryCaller.CallAsync(async () =>
                            await _respondentsServiceClient.GetRespondent(projectId, id, variable),
                        "Confirmit.Respondents.Service",
                        nameof(_respondentsServiceClient.GetRespondent))
                ).Content;

                return respondent;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> GetRespondentLanguageValue(int companyId, string projectId, int id)
        {
            try
            {
                if (_toggleSettingsProvider.GetReadInterviewLanguageDirectly(companyId))
                {
                    return (await _surveyQueries.GetRespondentLanguageId(companyId, projectId, id))?.ToString();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRespondentLanguageValue exception");
                return await GetRespondentVariableValue(projectId, id, "language");
            }

            return await GetRespondentVariableValue(projectId, id, "language");
        }

        public async Task<string> GetRespondentVariableValue(string projectId, int id, string variable)
        {
            var respondent = await GetRespondent(projectId, id, variable);
            return respondent?.Values[variable]?.ToString();
        }

        public async Task<int?> AddRespondent(string projectId, Respondent respondent)
        {
            var result = await _refitRetryCaller.CallAsync(
                async () => await _respondentsServiceClient.AddRespondentAsync(projectId, respondent),
                "Confirmit.Respondents.Service",
                nameof(_respondentsServiceClient.AddRespondentAsync));
            
            if (!result.IsSuccessStatusCode)
            {
                return null;
            }

            var uri = new Uri(result.Headers.Location.AbsoluteUri);

            return int.Parse(uri.Segments.Last());
        }
    }
}