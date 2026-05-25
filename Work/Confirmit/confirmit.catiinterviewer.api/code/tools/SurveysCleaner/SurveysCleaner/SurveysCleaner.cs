using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Identity.Sdk.Configuration;
using Confirmit.NetCore.IntegrationTestFramework.Authentication.Support;
using Confirmit.NetCore.IntegrationTestFramework.Authentication.TestContext;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Refit;
using SurveysCleaner.Refit;
using SurveysCleaner.Services;

namespace SurveysCleaner
{
    public class SurveysCleaner : ISurveysCleaner
    {
        private readonly ApiProvider _apiProvider;
        private readonly ILogger<SurveysCleaner> _logger;

        public SurveysCleaner(ILogger<SurveysCleaner> logger,
            ApiProvider apiProvider)
        {
            _logger = logger;
            _apiProvider = apiProvider;
        }

        public async Task DeleteCatiTestSurveys()
        {
            var token = await _apiProvider.GetAdminToken();
            var restApi = _apiProvider.GetAuthenticatedRestApiClient(token);

            //get surveys which starts with 'CATI Test survey Tag'
            var surveysList = await restApi.GetCatiTestSurveys(CancellationToken.None);
            _logger.LogInformation($"Found {surveysList.Length} surveys for deleting.");

            var deletedSurveysCount = 0;
            var notDeletedSurveysCount = 0;
            var closedInCatiSurveysCount = 0;
            var notClosedInCatiSurveysCount = 0;

            //try to close survey in cati and hard delete
            var watch = Stopwatch.StartNew();
            foreach (var survey in surveysList)
            {
                var supervisorApi = _apiProvider.GetAuthenticatedSupervisorApiClient(token, survey.CompanyId);
                try
                {
                    _logger.LogInformation($"Closing survey '{survey.Name} ({survey.ProjectId})' created {survey.Created} in company '{survey.CompanyName}'");
                    await supervisorApi.CloseSurveyAsync(survey.ProjectId);
                    closedInCatiSurveysCount++;
                }
                catch (Exception e)
                {
                    _logger.LogError( e.ToString());
                    notClosedInCatiSurveysCount++;
                }

                try
                {
                    _logger.LogInformation($"Deleting survey '{survey.Name} ({survey.ProjectId})' created {survey.Created} in company '{survey.CompanyName}'");
                    await restApi.HardDeleteSurvey(survey.ProjectId, CancellationToken.None);
                    deletedSurveysCount++;
                }
                catch (Exception e)
                {
                    _logger.LogError(e.ToString());
                    notDeletedSurveysCount++;
                }
            }

            watch.Stop();
            var elapsedTime = watch.Elapsed;

            _logger.LogInformation("Summary\n" +
                                   $"Elapsed time: {elapsedTime:hh\\:mm\\:ss\\:fff}\n" +
                                   $"Surveys found: {surveysList.Length}\n" +
                                   $"Surveys deleted: {deletedSurveysCount}\n" +
                                   $"Surveys failed to delete: {notDeletedSurveysCount}\n" +
                                   $"Surveys closed in CATI: {closedInCatiSurveysCount}\n" +
                                   $"Surveys failed to close: {notClosedInCatiSurveysCount}");
        }
    }
}
