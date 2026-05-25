using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Xunit;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class InterviewerSearchableFieldsTests : IntegrationTestBase<InterviewerSearchableFieldsFixture>, IClassFixture<InterviewerSearchableFieldsFixture>
{
    public InterviewerSearchableFieldsTests(ITestOutputHelper outputHelper, InterviewerSearchableFieldsFixture fixture) : base(outputHelper, fixture)
    {
    }
    
    [Fact]
    public async Task GetInterviewerSearchableFields_UpdateInterviewerSearchableFields_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1",
                    Open = true,
                    Questions =
                    [
                        new SingleQuestion() { Name = "q1", ReplicateDataForMultimode = true, Precodes = "1", EntityId = "q1" },
                        new SingleQuestion() { Name = "q2", ReplicateDataForMultimode = true, Precodes = "1", EntityId = "q2" },
                        new OpenTextQuestion() { Name = "q3", ReplicateDataForMultimode = true }
                    ]
                }
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        var survey = context.Surveys["S1"];
        
        var projectId = survey.ProjectId;

        using (Fixture.CreateScope(user))
        {
            var res = await Fixture.InterviewerSearchableFieldsService.Get(projectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var fields = res.Content?.ToList();
            Assert.Equal(7, fields?.Count);

            Assert.Equal("RespondentName", fields[0].Name);
            Assert.Equal("System", fields[0].Type);
            Assert.True(fields[0].IsSystem);
            Assert.True(fields[0].IsSelected);
            Assert.Equal(0, fields[0].OrderNumber);
            
            Assert.Equal("TelephoneNumber", fields[1].Name);
            Assert.Equal("System", fields[1].Type);
            Assert.True(fields[1].IsSystem);
            Assert.True(fields[1].IsSelected);
            Assert.Equal(1, fields[1].OrderNumber);
            
            Assert.Equal("ITSName", fields[2].Name);
            Assert.Equal("System", fields[2].Type);
            Assert.True(fields[2].IsSystem);
            Assert.True(fields[2].IsSelected);
            Assert.Equal(2, fields[2].OrderNumber);
            
            Assert.Equal("TimeToCall", fields[3].Name);
            Assert.Equal("System", fields[3].Type);
            Assert.True(fields[3].IsSystem);
            Assert.False(fields[3].IsSelected);
            Assert.Equal(3, fields[3].OrderNumber);
            
            Assert.Equal("q1", fields[4].Name);
            Assert.Equal("Single", fields[4].Type);
            Assert.False(fields[4].IsSystem);
            Assert.False(fields[4].IsSelected);
            Assert.Equal(4, fields[4].OrderNumber);
            
            Assert.Equal("q2", fields[5].Name);
            Assert.Equal("Single", fields[5].Type);
            Assert.False(fields[5].IsSystem);
            Assert.False(fields[5].IsSelected);
            Assert.Equal(5, fields[5].OrderNumber);
            
            Assert.Equal("q3", fields[6].Name);
            Assert.Equal("Open", fields[6].Type);
            Assert.False(fields[6].IsSystem);
            Assert.False(fields[6].IsSelected);
            Assert.Equal(6, fields[6].OrderNumber);

            var updatedFields = fields.Select(x => new InterviewerSearchableFieldForSelectionUpdateModel() { Name = x.Name }).ToList();
            updatedFields[0].IsSelected = false;
            updatedFields[0].OrderNumber = 6;
            updatedFields[1].IsSelected = true;
            updatedFields[1].OrderNumber = 1;
            updatedFields[2].IsSelected = false;
            updatedFields[2].OrderNumber = 2;
            updatedFields[3].IsSelected = false;
            updatedFields[3].OrderNumber = 3;
            updatedFields[4].IsSelected = false;
            updatedFields[4].OrderNumber = 4;
            updatedFields[5].IsSelected = true;
            updatedFields[5].OrderNumber = 5;
            updatedFields[6].IsSelected = true;
            updatedFields[6].OrderNumber = 0;
            
            var res2 = await Fixture.InterviewerSearchableFieldsService.Update(projectId, updatedFields.ToArray());
            Assert.Equal(HttpStatusCode.NoContent, res2.StatusCode);

            res = await Fixture.InterviewerSearchableFieldsService.Get(projectId);
            fields = res.Content?.ToList();

            Assert.Equal(7, fields?.Count);
            
            Assert.Equal("q3", fields[0].Name);
            Assert.Equal("Open", fields[0].Type);
            Assert.False(fields[0].IsSystem);
            Assert.True(fields[0].IsSelected);
            Assert.Equal(0, fields[0].OrderNumber);
            
            Assert.Equal("TelephoneNumber", fields[1].Name);
            Assert.Equal("System", fields[1].Type);
            Assert.True(fields[1].IsSystem);
            Assert.True(fields[1].IsSelected);
            Assert.Equal(1, fields[1].OrderNumber);

            Assert.Equal("ITSName", fields[2].Name);
            Assert.Equal("System", fields[2].Type);
            Assert.True(fields[2].IsSystem);
            Assert.False(fields[2].IsSelected);
            Assert.Equal(2, fields[2].OrderNumber);
            
            Assert.Equal("TimeToCall", fields[3].Name);
            Assert.Equal("System", fields[3].Type);
            Assert.True(fields[3].IsSystem);
            Assert.False(fields[3].IsSelected);
            Assert.Equal(3, fields[3].OrderNumber);
            
            Assert.Equal("q1", fields[4].Name);
            Assert.Equal("Single", fields[4].Type);
            Assert.False(fields[4].IsSystem);
            Assert.False(fields[4].IsSelected);
            Assert.Equal(4, fields[4].OrderNumber);
            
            Assert.Equal("q2", fields[5].Name);
            Assert.Equal("Single", fields[5].Type);
            Assert.False(fields[5].IsSystem);
            Assert.True(fields[5].IsSelected);
            Assert.Equal(5, fields[5].OrderNumber);
            
            Assert.Equal("RespondentName", fields[6].Name);
            Assert.Equal("System", fields[6].Type);
            Assert.True(fields[6].IsSystem);
            Assert.False(fields[6].IsSelected);
            Assert.Equal(6, fields[6].OrderNumber);
        }
    }
}