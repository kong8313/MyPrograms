using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class TrustedInterviewersTests : IntegrationTestBase<ServicesFixture>, IClassFixture<ServicesFixture>
    {
        private static readonly SharedSurvey TestSurvey = new();
        private readonly BBCCQueries _bbccQueries = new();
        
        public TrustedInterviewersTests(ServicesFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task CallToTrustedInterviewers_UserScope_Forbidden()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var result = await Fixture.TrustedInterviewersClient.GetParentGroups(1, Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
            }
        }

        [Fact]
        public async Task CallToTrustedInterviewers_TrustedScope_WithoutCompanyId_Error()
        {
            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var result = await Fixture.TrustedInterviewersClient.GetParentGroups(1);
                Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            }
        }

        [Fact]
        public async Task GetParentGroups_TrustedScope_Success()
        {
            var context = await new TestData
            {
                PersonGroups =
                [
                    new PersonGroup {
                        Tag = "PG1", 
                        Name = "TestGroup_" + Guid.NewGuid()
                    },
                    new PersonGroup {
                        Tag = "PG2", 
                        Name = "TestGroup_" + Guid.NewGuid()
                    },
                    new PersonGroup {
                        Tag = "PG3", 
                        Name = "TestGroup_" + Guid.NewGuid()
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1", MemberOfGroups = "PG1,PG2"
                    }
                ]
            }.CreateAsync(Fixture);
            
            var interviewer = context.Persons["P1"];
            var group1 = context.PersonGroups["PG1"];
            var group2 = context.PersonGroups["PG2"];
            var group3 = context.PersonGroups["PG3"];

            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var result = await Fixture.TrustedInterviewersClient.GetParentGroups(interviewer.Id, context.Company.Id);
                var parentGroupNames = result.Content.ToList();
                Assert.NotNull(parentGroupNames);
                Assert.Contains(group1.Data.Name, parentGroupNames);
                Assert.Contains(group2.Data.Name, parentGroupNames);
                Assert.DoesNotContain(group3.Data.Name, parentGroupNames);
            }
        }

        [Fact]
        public async Task UpdateActiveQuestion_TrustedScope_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurvey)
                    {
                        Tag = "S1",
                        Assigns = "P1",
                        Interviews = [new Interview { Tag = "S1.I1", TelephoneNumber = "111", Call = new Call() }]
                    }
                ],
                Persons = [new Person { Tag = "P1" }]
            }.CreateAsync(Fixture);
        
            var survey = context.Surveys["S1"];
            var interviewerId = context.Persons["P1"].Id;
            var interview = context.Interviews["S1.I1"];

            await _bbccQueries.EmulateBBCCLogin(
                interviewerId, context.Company.Id, false, 0, survey.SurveyId, interview.Id);

            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var result = await Fixture.TrustedInterviewersClient.UpdateActiveQuestion(
                    interviewerId, context.Company.Id, survey.ProjectId, "q1");
                
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                
                var tasks = await Fixture.GetTask(context.Company.Id, survey.SurveyId, interviewerId);

                Assert.NotNull(tasks);
                Assert.Equal("q1", tasks.State);
            }
        }
    }
}
