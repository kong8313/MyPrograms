using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class RespondentService
    {
        private readonly IRespondentsClient _respondentsClient;
        private readonly CatiWebServices _catiWebServices;

        public RespondentService(IRespondentsClient respondentsClient, CatiWebServices catiWebServices)
        {
            _respondentsClient = respondentsClient;
            _catiWebServices = catiWebServices;
        }

        public async Task<int> AddRespondentAsync(int companyId, string projectId, int its, RespondentsInfo importDefinition)
        {
            var result = await _respondentsClient.AddRespondentAsync(projectId, importDefinition);
            var respId = GetRespondentIdFromOutput(result, projectId);

            return respId;
        }

        public async Task DeleteRespondentsInCatiAsync(int companyId, string projectId, int[] respIds)
        {
            var managementService = _catiWebServices.GetMultimodeManagementService(companyId);
            int operationId = managementService.DeleteRespondentsAsync(respIds, projectId);

            var timer = Stopwatch.StartNew();
            AsyncOperationInfo info;
            do
            {
                await Task.Delay(250);
                info = managementService.GetAsyncOperationInfo(operationId);
            } while (timer.Elapsed.TotalMinutes < 1 && info.State != AsyncOperationState.Completed);

            if (info.State != AsyncOperationState.Completed)
            {
                throw new Exception("Failed to delete respondents");
            }
        }

        private static int GetRespondentIdFromOutput(HttpResponseMessage result, string projectId)
        {
            if (result.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception($"Couldn't connect to respondents service. /// surveyId={projectId}, statusCode={result.StatusCode}");
            }

            var match = Regex.Match(result.Headers.Location.AbsoluteUri, @"respondents/(\d+)/*");
            return Convert.ToInt32(match.Groups[1].Value);
        }
    }
}
