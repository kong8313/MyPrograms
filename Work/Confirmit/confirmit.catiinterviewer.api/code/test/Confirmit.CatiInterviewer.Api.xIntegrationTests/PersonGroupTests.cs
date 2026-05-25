using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using System.Threading.Tasks;
using xRetry;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

public class PersonGroupTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    public PersonGroupTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task GetPersonGroups_OnlyNotAdministrativeGroupsExpected()
    {
        var context = await new TestData() {
            Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword", MemberOfGroups = "PG1,PG2,PG5"} },
            PersonGroups = new[] {
                new PersonGroup { Tag = "PG1", Name = "PG1" },
                new PersonGroup { Tag = "PG2", Name = "PG2" },
                new PersonGroup { Tag = "PG3", Name = "PG3" },
                new PersonGroup { Tag = "PG4", Name = "PG4" },
                new PersonGroup { Tag = "PG5", Name = "PG5" },
            }
        }.CreateAsync(Fixture);
        
        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
        {
            var databaseQueries = scope.GetService<DataBaseQueries>();
            var personQueries = scope.GetService<IPersonQueries>();

            var group1 = await personQueries.TryGetGroupByName(context.Company.Id, context.PersonGroups["PG1"].Data.Name);
            var group2 = await personQueries.TryGetGroupByName(context.Company.Id, context.PersonGroups["PG3"].Data.Name);
            await databaseQueries.SetAdministrativeGroupAsync(context.Company.Id, group1);
            await databaseQueries.SetAdministrativeGroupAsync(context.Company.Id, group2);
            
            var groups = await personQueries.GetGroups(context.Company.Id, context.Persons["P1"].Id);

            Assert.Equal(3, groups.Length);
            Assert.Contains(context.PersonGroups["PG2"].Id, groups);
            Assert.Contains(context.PersonGroups["PG5"].Id, groups);
            Assert.DoesNotContain(context.PersonGroups["PG1"].Id, groups);
            Assert.DoesNotContain(context.PersonGroups["PG3"].Id, groups);
            Assert.DoesNotContain(context.PersonGroups["PG4"].Id, groups);
        }
    }
}