using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using xRetry;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

public class ActivityLogTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    public ActivityLogTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task FlushesEntriesWithAndWithoutDetailsToDatabase()
    {
        var eventName1 = $"TestEvent1_{Guid.NewGuid():N}";
        var eventName2 = $"TestEvent2_{Guid.NewGuid():N}";
        const int eventTypeId1 = 9998;
        const int eventTypeId2 = 9999;

        var context = await new TestData
        {
            Persons = [new Person { Tag = "P1" }]
        }.CreateAsync(Fixture);

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
        {
            var serviceProvider = scope.ServiceProvider;
            var activityLogService = serviceProvider.GetRequiredService<IActivityLogService>();
            var helper = serviceProvider.GetRequiredService<ActivityLoggerHelper>();
            var settings = serviceProvider.GetRequiredService<IOptions<ActivityLogSettings>>().Value;

            Assert.True(settings.Enabled);

            helper.LogActivityNow(
                activityEventTypeId: eventTypeId1,
                activityEventName: eventName1,
                companyId: context.Company.Id,
                interviewerSid: context.Persons["P1"].Id,
                details: new Dictionary<string, string>
                {
                    { "TimezoneId", "123" },
                    { "DialingMode", "Preview" },
                    { "RespondentName", "John Doe" }
                });
            
            helper.LogActivityNow(
                activityEventTypeId: eventTypeId2,
                activityEventName: eventName2,
                companyId: context.Company.Id,
                interviewerSid: context.Persons["P1"].Id,
                details: null);

            await activityLogService.FlushAsync(CancellationToken.None);

            var db = serviceProvider.GetRequiredService<DataBaseQueries>();
            var entry = await db.FindLastActivityLogAsync(context.Company.Id, context.Persons["P1"].Id, eventTypeId1, eventName1);

            Assert.NotNull(entry);
            Assert.Equal(Environment.MachineName, entry.ServerName);

            Assert.False(string.IsNullOrEmpty(entry.Details));
            var details = XDocument.Parse(entry.Details);
            Assert.Equal("123", details.Root?.Element("TimezoneId")?.Value);
            Assert.Equal("Preview", details.Root?.Element("DialingMode")?.Value);
            Assert.Equal("John Doe", details.Root?.Element("RespondentName")?.Value);
            
            entry = await db.FindLastActivityLogAsync(context.Company.Id, context.Persons["P1"].Id, eventTypeId2, eventName2);
            
            Assert.NotNull(entry);
            Assert.Null(entry.Details);
        }
    }
}

