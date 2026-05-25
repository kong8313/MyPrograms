using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Call = Confirmit.NetCore.Cati.TestFramework.Data.Call;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using PersonGroup = Confirmit.NetCore.Cati.TestFramework.Data.PersonGroup;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

[Collection(TestCollections.DialerSpecificTests)]
public class InternalTransferTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    private readonly DialerSpecificTestsCollectionFixture _companyNameFixture;
    
    public InternalTransferTests(FixtureImp fixture, ITestOutputHelper outputHelper, DialerSpecificTestsCollectionFixture companyNameFixture) : base(outputHelper, fixture)
    {
        _companyNameFixture = companyNameFixture;
    }

    [Fact]
    public async Task GetInternalTransferTargets_SeveralPersonGroupsWithDifferentLoggedPersons_ResultIsCorrect()
    {
        var context = await new TestData()
        {
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Surveys = new[]
            {
                new Survey
                {
                    Tag = "S1", Assigns = "P1,PG.None,PG.Same,PG.Cross", DialingMode = DialingMode.Preview,
                    Interviews = new[] { new Interview() { Tag = "S1.I1" } }
                },
                new Survey { Tag = "S2", Assigns = "PG.None,PG.Same,PG.Cross", Interviews = new[] { new Interview() { Tag = "S2.I1" } } },
            },
            Persons = new[]
            {
                new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic },
                new Person()
                {
                    Tag = "P.Auto.Same", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG.Same,PG.Administrative"
                }, // +1(PG.Same)
                new Person()
                {
                    Tag = "P.Auto.Both", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG.Same,PG.Cross,PG.Administrative"
                }, // +1(PG.Same)  +1(PG.Cross)
            },
            PersonGroups = new[]
            {
                new PersonGroup() { Tag = "PG.None", Name = "PG.None.Name", Description = "PG.None.Description" },
                new PersonGroup()
                {
                    Tag = "PG.Same", Name = "PG.Same.Name", Description = "PG.Same.Description",
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey
                },
                new PersonGroup()
                {
                    Tag = "PG.Cross", Name = "PG.Cross.Name", Description = "PG.Cross.Description",
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                },
                new PersonGroup()
                {
                    Tag = "PG.Administrative", Name = "PG.Administrative.Name", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                }
            },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.AllowTransferToAssignedSurveysOnly", false }
            }
        }.CreateAsync(Fixture);

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
        using (var scope2 = await Fixture.CreateConsoleScopeAsync(context, "P.Auto.Same"))
        using (var scope3 = await Fixture.CreateConsoleScopeAsync(context, "P.Auto.Both"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

            var api = scope.GetService<IInterviewerApi>();
            var databaseQueries = scope.GetService<DataBaseQueries>();
            var personQueries = scope.GetService<IPersonQueries>();

            var administrativeGroup = await personQueries.TryGetGroupByName(context.Company.Id, context.PersonGroups["PG.Administrative"].Data.Name);
            await databaseQueries.SetAdministrativeGroupAsync(context.Company.Id, administrativeGroup);

            await api.WaitConfiguringTelephonyStateAsync();
            await api.Commands().ConfigureTelephonyAsync();
            await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

            var response = await GetInternalTransferTargets(scope);

            var sameGroup = response.FirstOrDefault(x => x.Name == context.PersonGroups["PG.Same"].Data.Name);
            Assert.NotNull(sameGroup);
            var crossGroup = response.FirstOrDefault(x => x.Name == context.PersonGroups["PG.Cross"].Data.Name);
            Assert.NotNull(crossGroup);
            var noneGroup = response.FirstOrDefault(x => x.Name == context.PersonGroups["PG.None"].Data.Name);
            Assert.Null(noneGroup);
            var administrative = response.FirstOrDefault(x => x.Name == context.PersonGroups["PG.Administrative"].Data.Name);
            Assert.Null(administrative); //endpoint should not return administrative groups

            // Same group should have 2 logged in users
            Assert.Equal(2, sameGroup.CountOfFreeInterviewersLoggedIn);
            Assert.Equal(2, sameGroup.CountOfTotalInterviewersLoggedIn);
            // Cross group should have 1 logged in users
            Assert.Equal(1, crossGroup.CountOfFreeInterviewersLoggedIn);
            Assert.Equal(1, crossGroup.CountOfTotalInterviewersLoggedIn);
        }
    }

    /// <summary>
    /// This test should verify that only assigned person groups will be returned after GetInternalTransferTargets call
    /// when Console.AllowTransferToAssignedSurveysOnly system setting is true
    /// Now Assigns property of Survey object do not assign groups on surveys (it assigns persons only)
    /// CATI-4926 will provide new endpoints to assign groups and persons to surveys and vice versa
    /// Need to use these new endpoints in Confirmit.NetCore.Cati.TestFramework package and provide an ability to assign
    /// groups on surveys. After that action the test can be finished
    /// </summary>
    [Fact]
    public async Task GetInternalTransferTargets_AllowTransferToAssignedSurveysOnlyIsTrue_OnlyAssignedToSurveyGroupsAreReturned()
    {
        var context = await new TestData
        {
            Dialers = new Dialer[] { new PredictiveDialer { Tag = "D1" } },
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            Surveys = new[]
            {
                new Survey
                {
                    Tag = "S1", Assigns = "P.Auto1,PG.Group2,PG.Group3", DialingMode = DialingMode.Preview,
                    Interviews = new[] { new Interview() { Tag = "S1.I1", Call = new Call() { Priority = 100 } } }
                },
                new Survey { Tag = "S2", Assigns = "P.Auto2,PG.Group1,PG.Group2", Interviews = new[] { new Interview { Tag = "S2.I1" } } },
            },
            Persons = new[]
            {
                new Person { Tag = "P.Auto1", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG.Group1,PG.Group3" },
                new Person { Tag = "P.Auto2", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG.Group2,PG.Group3" },
                new Person { Tag = "P.Auto3", TaskChoice = TaskChoiceMode.Automatic, MemberOfGroups = "PG.Group3,PG.Group3" },
            },
            PersonGroups = new[]
            {
                new PersonGroup
                {
                    Tag = "PG.Group1", Name = "PG.Group1.Name", Description = "PG.Group1.Description",
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                },
                new PersonGroup
                {
                    Tag = "PG.Group2", Name = "PG.Group2.Name", Description = "PG.Group2.Description",
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                },
                new PersonGroup
                {
                    Tag = "PG.Group3", Name = "PG.Group3.Name", Description = "PG.Group3.Description",
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                }
            },
            SystemSettings = new Dictionary<string, object>
            {
                { "Console.AllowTransferToAssignedSurveysOnly", true }
            }
        }.CreateAsync(Fixture);

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P.Auto1"))
        using (var scope2 = await Fixture.CreateConsoleScopeAsync(context, "P.Auto2"))
        using (var scope3 = await Fixture.CreateConsoleScopeAsync(context, "P.Auto3"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P.Auto1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P.Auto1,S1.I1", CallOutcome.Connected);

            var databaseQueries = scope.GetService<DataBaseQueries>();
            var personQueries = scope.GetService<IPersonQueries>();

            var administrativeGroup = await personQueries.TryGetGroupByName(context.Company.Id, context.PersonGroups["PG.Group3"].Data.Name);
            await databaseQueries.SetAdministrativeGroupAsync(context.Company.Id, administrativeGroup);

            var api = scope.GetService<IInterviewerApi>();
            await api.WaitConfiguringTelephonyStateAsync();
            await api.Commands().ConfigureTelephonyAsync();
            await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

            var response = await GetInternalTransferTargets(scope);

            Assert.Single(response); //administrative group not returned 
            var group = response[0];
            Assert.Equal(context.PersonGroups["PG.Group2"].Data.Name, group.Name);
            Assert.Equal(context.PersonGroups["PG.Group2"].Data.Description, group.Description);

            Assert.Equal(1, group.CountOfFreeInterviewersLoggedIn);
            Assert.Equal(1, group.CountOfTotalInterviewersLoggedIn);
        }
    }

    private async Task<List<InternalTransferTarget>> GetInternalTransferTargets(IServiceScope scope)
    {
        var response = await scope.GetService<IInterviewerApi>().GetInternalTransferTargetsAsync();
        Assert.NotNull(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var externalTransferTargets = JsonSerializer.Deserialize<List<InternalTransferTarget>>(content, new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new OperationDataJsonConverter() }
        });

        return externalTransferTargets;
    }
}