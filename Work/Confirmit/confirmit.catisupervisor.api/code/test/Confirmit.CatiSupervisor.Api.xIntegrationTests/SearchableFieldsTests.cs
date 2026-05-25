using System.Collections.Generic;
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

public class SearchableFieldsTests : IntegrationTestBase<SearchableFieldsFixture>, IClassFixture<SearchableFieldsFixture>
{
    public SearchableFieldsTests(ITestOutputHelper outputHelper, SearchableFieldsFixture fixture) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task GetSearchableFields_UpdateSearchableFields_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1",
                    Open = true,
                    Questions =
                    [
                        new SingleQuestion() { Name = "q1", ReplicateDataForMultimode = true, Precodes = "1,2", EntityId = "q1" },
                        new SingleQuestion() { Name = "q2", ReplicateDataForMultimode = true, Precodes = "1a,2a", EntityId = "q2" },
                        new OpenTextQuestion() { Name = "q3", ReplicateDataForMultimode = true },
                        new NumericQuestion() { Name = "q4", ReplicateDataForMultimode = true, VariableType = SurveyDesign.Model.Forms.VariableDataType.Normal},
                    ]
                }
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        var projectId = context.Surveys["S1"].ProjectId;

        using (Fixture.CreateScope(user))
        {
            var res = await Fixture.SearchableFieldsService.Get(projectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var fields = res.Content.ToList();
            fields.Sort((f1, f2) => f1.Name.CompareTo(f2.Name));
            Assert.Equal(4, fields.Count);

            Assert.Equal("q1", fields[0].Name);
            Assert.Equal("Single", fields[0].Type);
            Assert.False(fields[0].IsSystem);

            Assert.Equal("q2", fields[1].Name);
            Assert.Equal("Single", fields[1].Type);
            Assert.False(fields[1].IsNumeric);
            Assert.False(fields[1].IsSystem);

            Assert.Equal("q3", fields[2].Name);
            Assert.Equal("Open", fields[2].Type);
            Assert.False(fields[2].IsNumeric);
            Assert.False(fields[2].IsSystem);

            Assert.Equal("q4", fields[3].Name);
            Assert.Equal("Numeric", fields[3].Type);
            Assert.True(fields[3].IsNumeric);
            Assert.False(fields[3].IsSystem);

            var updatedFields = fields.Select(x => new SearchableFieldForSelectionUpdateModel() { Name = x.Name }).ToList();
            updatedFields[0].IsSelected = true;
            updatedFields[1].IsSelected = true;
            updatedFields[2].IsSelected = true;

            var res2 = await Fixture.SearchableFieldsService.Update(projectId, updatedFields.ToArray());
            Assert.Equal(HttpStatusCode.NoContent, res2.StatusCode);

            res = await Fixture.SearchableFieldsService.Get(projectId);
            fields = res.Content.ToList();
            fields.Sort((f1, f2) => f1.Name.CompareTo(f2.Name));

            AssertFieldsAreEquals(updatedFields, fields);
            updatedFields[0].IsSelected = false;
            updatedFields[1].IsSelected = true;
            updatedFields[2].IsSelected = false;

            await Fixture.SearchableFieldsService.Update(projectId, updatedFields.ToArray());
            res = await Fixture.SearchableFieldsService.Get(projectId);
            fields = res.Content.ToList();
            fields.Sort((f1, f2) => f1.Name.CompareTo(f2.Name));

            AssertFieldsAreEquals(updatedFields, fields);
        }
    }

    private void AssertFieldsAreEquals(List<SearchableFieldForSelectionUpdateModel> expected, List<SearchableFieldForSelection> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].Name, actual[i].Name);
            Assert.Equal(expected[i].IsSelected, actual[i].IsSelected);
        }
    }
}