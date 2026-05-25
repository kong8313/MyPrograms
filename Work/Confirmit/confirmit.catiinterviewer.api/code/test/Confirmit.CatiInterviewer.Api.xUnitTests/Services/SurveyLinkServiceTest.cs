using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Services;

public class SurveyLinkServiceTest
{
    private readonly ITestOutputHelper _outputHelper;

    public SurveyLinkServiceTest(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }
    
    [Fact]
    public async Task EnforceCatiHostNameForSurveys_InterviewUrlIsChanged()
    {
        var context = new TestData().Create();

        var serviceProvider = context.InitializeServices(_outputHelper);
        var configurationService = serviceProvider.GetService<IConfirmitConfigurationService>();
        var surveyLinkClient = serviceProvider.GetService<ISurveyLinksClient>();
        IOptions<UrlSettingsProvider> urlSettings = Options.Create(new UrlSettingsProvider() {ClusterSuffix = "cluster", ProxySuffix = "proxy", WebServiceAuthoring = "authoring"});
        var logger = new RetryCallerTest.DiagnosticLogger<RefitRetryCaller>();
        
        var surveyLinkService = new SurveyLinksService(new DomainProvider(configurationService, urlSettings), new RefitRetryCaller(logger), surveyLinkClient, configurationService);
        
        // Url overridden from Mocked Link Api
        Assert.Equal("http://test.hostname/", await surveyLinkService.GetInterviewUrl("p1", 0, 0, "0", 0, 0, true));
        // Url not overridden from Mocked Link Api
        Assert.Equal("http://cati-link-from-api.com", await surveyLinkService.GetInterviewUrl("p1", 0, 0, "0", 0, 0, false));
    }
}