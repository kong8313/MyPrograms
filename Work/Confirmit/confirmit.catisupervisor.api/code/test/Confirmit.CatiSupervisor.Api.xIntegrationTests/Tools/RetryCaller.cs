using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools
{
    public class RetryCaller : IRetryCaller
    {
        public async Task<HttpResponseMessage> CallAsync(Func<Task<HttpResponseMessage>> apiCall, string errorMessage)
        {
            int cnt = 0;
            while (true)
            {
                var response = await apiCall();
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }
                
                cnt++;
                if (cnt > 5)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    throw new Exception(errorMessage + $" Response content: {responseContent}.");
                }

                await Task.Delay(1000);
            }
        }
    }
}
