using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class GlobalSearchTests : IntegrationTestBase<GlobalSearchFixture>, IClassFixture<GlobalSearchFixture>
{
    public UserSurveyPermissionsHelper _userPermissionsHelper;
    public GlobalSearchTests(GlobalSearchFixture fixture, ITestOutputHelper outputHelper) 
        : base(outputHelper, fixture)
    {
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
    }

    [Fact]
    public async Task Search_WithValidQuery_ReturnsResults()
    {
        var testIdentifier = Guid.NewGuid().ToString();
        var groupName = "TestGroup" + testIdentifier;
        var surveyName = "TestSurvey" + testIdentifier;
        var personName = "TestPerson" + testIdentifier;
        var schedulingName = "TestScheduling" + testIdentifier;
        var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        Name = surveyName,
                    },
                    new Survey() {
                        Tag = "S2",
                        Name = surveyName,
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag = "P1", Name = personName
                    },
                ],
            PersonGroups =
            [
                new PersonGroup() {
                    Tag = "PG1",
                    Name = groupName,
                    Description = "Test group 1 description",
                },
            ],
            SchedulingScripts = [
                new SchedulingScript() {
                    Tag = "SS1",
                    Name = schedulingName,
                }
            ]
        }.CreateAsync(Fixture);
        
        using (var scope = Fixture.CreateScope(Fixture.User))
        {
            var surveyId = context.Surveys["S1"].SurveyId;

            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, Fixture.User.UserName);
            
            var result = (await Fixture.GlobalSearchService.SearchAsync(testIdentifier)).Content;

            Assert.NotNull(result);
            Assert.Empty(result.ExtendedStatusGroups);
            // Single survey returned because of survey permissions
            Assert.Single(result.Surveys);
            Assert.Single(result.SchedulingScripts);
            Assert.Single(result.Interviewers);
            Assert.Single(result.InterviewerGroups);
            
            Assert.Equal(context.Surveys["S1"].ProjectId, result.Surveys[0].Id);
            Assert.Equal(context.Surveys["S1"].SurveyId, result.Surveys[0].InternalId);
            Assert.Equal(context.Surveys["S1"].Data.Name, result.Surveys[0].Name);
            
            Assert.Equal(context.Persons["P1"].Id, result.Interviewers[0].InternalId);
            Assert.Equal(context.Persons["P1"].Data.Name, result.Interviewers[0].Id);
            Assert.Equal("", result.Interviewers[0].Name);
            
            Assert.Equal(context.PersonGroups["PG1"].Id, result.InterviewerGroups[0].InternalId);
            Assert.Equal(context.PersonGroups["PG1"].Data.Name, result.InterviewerGroups[0].Id);
            Assert.Equal(context.PersonGroups["PG1"].Data.Description, result.InterviewerGroups[0].Name);
            
            Assert.Equal(context.SchedulingScripts["SS1"].Id, result.SchedulingScripts[0].InternalId);
            Assert.Equal(context.SchedulingScripts["SS1"].Data.Name, result.SchedulingScripts[0].Id);
            Assert.Equal("Launched", result.SchedulingScripts[0].Name);
            
            result = (await Fixture.GlobalSearchService.SearchAsync("Default group")).Content;

            Assert.NotNull(result);
            Assert.Single(result.ExtendedStatusGroups);
            Assert.Empty(result.Surveys);
            Assert.Empty(result.SchedulingScripts);
            Assert.Empty(result.Interviewers);
            Assert.Empty(result.InterviewerGroups);
            
            Assert.Equal(27, result.ExtendedStatusGroups[0].InternalId);
            Assert.Equal("Default group", result.ExtendedStatusGroups[0].Id);
            Assert.Empty(result.ExtendedStatusGroups[0].Name);
        }
    }
    
    [Fact]
    public async Task SearchTextIsTooShort_BadRequest()
    {
        using (var scope = Fixture.CreateScope(Fixture.User))
        {
            var result = await Fixture.GlobalSearchService.SearchAsync("a");

            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        }
    }
}