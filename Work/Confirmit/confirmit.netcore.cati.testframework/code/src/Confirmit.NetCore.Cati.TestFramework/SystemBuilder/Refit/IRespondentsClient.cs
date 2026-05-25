using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Refit;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit
{
    public interface IRespondentsClient
    {
        [Post("/{projectId}/respondents")]
        Task<HttpResponseMessage> AddRespondentAsync([AliasAs("projectId")] string projectId, [Body] RespondentsInfo importDefinition);
    }

    public class RespondentsInfo
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("values")]
        public Dictionary<string, object> Values { get; set; }
        [JsonProperty("links")]
        public Dictionary<string, string> Links { get; set; }
    }
}