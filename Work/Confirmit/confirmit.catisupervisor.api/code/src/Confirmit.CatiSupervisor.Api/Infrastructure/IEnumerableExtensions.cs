using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public static class IEnumerableExtensions
    {
        public static async IAsyncEnumerable<string> GetAsJson<T>(this IAsyncEnumerable<T> collection)
        {
            var settings = new JsonSerializerSettings {
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                DateTimeZoneHandling = DateTimeZoneHandling.Utc
            };
            settings.Converters.Add(new StringEnumConverter() { NamingStrategy = new CamelCaseNamingStrategy()});

            await foreach (var item in collection)
            {
                yield return JsonConvert.SerializeObject(item, settings);
            }
        }
    }
}