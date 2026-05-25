using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.Configuration;
using Refit;
using Confirmit.NetCore.Cati.Framework.Common;
using Newtonsoft.Json;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class DialerGenerators
    {
        public class Notifications
        {
            public class CallOutcome
            {
                public const string Delay = "Notifications.CallOutcome.Delay";
                public const string Value = "Notifications.CallOutcome.Value";
            }
        }
    }

    public class DialerService : IDisposable
    {
        private IConfiguration _configuration;
        private readonly IServiceFixture _serviceFixture;
        private readonly TestContext _context;
        private readonly RefitSettings _refitSettings;

        private const string OwnerPrefix = "CATI.IntegrationTests";

        public DialerService(IConfiguration configuration, IServiceFixture serviceFixture, TestContext context)
        {
            _configuration = configuration;
            _serviceFixture = serviceFixture;
            _context = context;
            _refitSettings = new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(
                    new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    })
            };
        }

        public DialerService SetupOutcome(string dialerTag, string filterTags, CallOutcome outcome)
        {
            return Setup(dialerTag, filterTags, DialerGenerators.Notifications.CallOutcome.Value,
                ((int)outcome).ToString());
        }

        public DialerService Setup(string dialerTag, string filterTags, string generatorName, string value)
        {
            var dialer = _context.Dialers[dialerTag];
            var tags = filterTags.Split(',');

            if (tags.Length == 0)
                throw new Exception("Filter can't be empty");

            PersonRef person = _context.Persons.Values.SingleOrDefault(x => tags.Contains(x.Tag));
            SurveyRef survey = _context.Surveys.Values.SingleOrDefault(x => tags.Contains(x.Tag));
            InterviewRef interview = _context.Interviews.Values.SingleOrDefault(x => tags.Contains(x.Tag));

            string projectId = survey?.ProjectId ?? interview?.Survey?.ProjectId;

            var filter = new GeneratorFilter
            {
                CompanyId = _context.Company.Id,
                DialerId = dialer.Id,
                AgentId = person?.Id,
                CampaignId = projectId == null ? (long?)null : long.Parse(projectId.Substring(1)),
                InterviewId = interview?.Id
            };

            var owner = $"{OwnerPrefix}.{_serviceFixture.TestName}";

            var api = GetApi(dialer);
            var behavior = new GeneratorBehavior
            {
                Id = "",
                Filter = filter,
                Owner = owner,
                Type = GeneratorBehaviorType.Value,
                Value = value
            };

            try
            {
                api.AddGeneratorBehavior(generatorName, behavior).Wait();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occured during request to url '{GetBaseUrl(dialer)}'.", ex);
            }

            return this;
        }

        public string CreateInboundCall(string dialerTag, string ddiNumber, string cliNumber)
        {
            var dialer = _context.Dialers[dialerTag];

            var api = GetApi(dialer);
            var call = new InboundCall
            {
                CompanyId = _context.Company.Id,
                DialerId = dialer.Id,
                DdiNumber = ddiNumber,
                CliNumber = cliNumber,
                InboudCallId = Guid.NewGuid().ToString()
            };

            try
            {
                api.CreateInboundCall(call).Wait();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occured during request to url '{GetBaseUrl(dialer)}'.", ex);
            }

            return call.InboudCallId;

        }

        private IDialerSimulatorApi GetApi(DialerRef dialer)
        {
            return RestService.For<IDialerSimulatorApi>(GetBaseUrl(dialer), _refitSettings);
        }

        private string _baseUrl;
        
        private string GetBaseUrl(DialerRef dialer)
        {
            if(!string.IsNullOrEmpty(_baseUrl))
                return _baseUrl;
            
            var webApiUri = new Uri(_configuration.GetValue<string>($"IntegrationTests:DialerSettings:{dialer.Data.Name}:WebApiUrl"));
            if (webApiUri.Host.Contains("localhost"))
            {
                return _baseUrl = webApiUri.AbsoluteUri;
            }

            var webServiceBaseHost = new Uri(ConfirmitConfiguration.GetStringValue("WebServiceBaseUrl", null)).Host;
            var builder = new UriBuilder(webApiUri)
            {
                Host = webServiceBaseHost
            };
            
            return _baseUrl = builder.Uri.AbsoluteUri;
        }

        public async Task DeleteDialer(int companyId, int dialerId)
        {
            var apiUrls = _configuration.GetSection("IntegrationTests:DialerSettings").GetChildren()
                .Select(x => x.GetValue<string>("WebApiUrl")).ToArray();

            foreach (var apiUrl in apiUrls)
            {
                var api = RestService.For<IDialerSimulatorApi>(apiUrl, _refitSettings);
                await api.DeleteDialer(companyId, dialerId);
            }
        }

        public void Dispose()
        {
            try
            {
                var apiUrls = _configuration.GetSection("IntegrationTests:DialerSettings").GetChildren()
                    .Select(x => x.GetValue<string>("WebApiUrl")).ToArray();

                foreach (var apiUrl in apiUrls)
                {
                    var api = RestService.For<IDialerSimulatorApi>(apiUrl, _refitSettings);
                    var generators = api.GetGenerators().ConfigureAwait(false).GetAwaiter().GetResult();
                    foreach (var generator in generators)
                    {
                        foreach (var behavior in generator.Behaviors)
                        {
                            if (behavior.Owner?.StartsWith(OwnerPrefix) == true)
                            {
                                try
                                {
                                    api.DeleteGeneratorBehavior(generator.Name, behavior.Id).Wait();
                                }
                                catch (Exception ex)
                                {
                                    Trace.TraceError(ex.ToString());
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError(ex.ToString());
            }
        }
    }
}