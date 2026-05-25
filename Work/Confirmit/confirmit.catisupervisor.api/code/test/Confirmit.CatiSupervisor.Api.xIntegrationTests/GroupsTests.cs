using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using PersonGroup = Confirmit.NetCore.Cati.TestFramework.Data.PersonGroup;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class GroupsTests : IntegrationTestBase<GroupsFixture>, IClassFixture<GroupsFixture>
{
    public GroupsTests(GroupsFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }


    [Fact]
    public async Task AddInterviewerGroups_GroupsListWithOdata_CorrectDataExpected()
    {
        var context = await new TestData {
            PersonGroups =
            [
                new PersonGroup() {
                    Tag = "PG1",
                    Name = "TestGroup" + Guid.NewGuid(),
                    Description = "Test group 1 description",
                    InboundBehavior = InboundGroupBehavior.DeliverCallsFromOtherSurvey,
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey
                },
                new PersonGroup() {
                    Tag = "PG2",
                    Name = "TestGroup" + Guid.NewGuid(),
                    Description = "Test group 2 description",
                    InboundBehavior = InboundGroupBehavior.DeliverCallsFromTheSameSurvey,
                    TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey
                }
            ]
        }.CreateAsync(Fixture);
        var user = await Fixture.CreateUserContextWithCatiSuperviseInterviewersPermission(context);
        using (Fixture.CreateScope(user))
        {
            var group1 = context.PersonGroups["PG1"].Data;
            var group1Id = context.PersonGroups["PG1"].Id;
            var group2 = context.PersonGroups["PG2"].Data;
            var group2Id = context.PersonGroups["PG2"].Id;

            int top = 10;
            int skip = 0;
            string orderby = null;
            string filter = null;
            var result = await Fixture.GroupsService.GetGroupsWithOdata(top, skip, orderby, filter);

            Assert.True(result.Count() >= 2);

            orderby = "description";
            filter = $"id eq {group1Id} or id eq {group2Id}";
            result = await Fixture.GroupsService.GetGroupsWithOdata(top, skip, orderby, filter);
            Assert.Equal(2, result.Count());
            var groups = result.ToArray();

            Assert.Equal(group1Id, groups[0].Id);
            Assert.Equal(group1.Name, groups[0].Name);
            Assert.Equal(group1.Description, groups[0].Description);
            Assert.Equal((byte)group1.TransferBehavior, groups[0].TransferBehavior);
            Assert.Equal((byte)group1.InboundBehavior, groups[0].InboundBehavior);

            Assert.Equal(group2Id, groups[1].Id);
            Assert.Equal(group2.Name, groups[1].Name);
            Assert.Equal(group2.Description, groups[1].Description);
            Assert.Equal((byte)group2.TransferBehavior, groups[1].TransferBehavior);
            Assert.Equal((byte)group2.InboundBehavior, groups[1].InboundBehavior);
        }
    }
}