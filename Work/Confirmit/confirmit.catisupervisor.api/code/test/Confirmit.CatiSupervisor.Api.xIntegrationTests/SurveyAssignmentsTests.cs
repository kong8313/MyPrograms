using System.Net;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using System.Linq;
using Xunit;
using System.Threading.Tasks;
using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyAssignmentsTests : IntegrationTestBase<SurveysAssignmentsFixture>, IClassFixture<SurveysAssignmentsFixture>
{
    private static TestContext _sharedContext;
    private readonly InterviewerQueries _interviewerQueries;

    public SurveyAssignmentsTests(SurveysAssignmentsFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
        _interviewerQueries = new InterviewerQueries();
    }

    [Theory]
    [InlineData(6)]
    [InlineData(6, 1, 0, false)]
    [InlineData(1, 4)]
    [InlineData(1, 4, 1, false)]
    [InlineData(7, 1)]
    [InlineData(6, 2, 0, false)]
    [InlineData(5, 5, 5)]
    [InlineData(3, 0, 2, false)]
    public async Task SetAssignments_DeleteAssignments_Success(int personsNumber, int groupsNumber = 0, int callsNumber = 0, bool bulk = true)
    {
        await PrepareSharedContext(10, 10, 10);

        var catiProjectAdministrate = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiProjectAdministrate], _sharedContext);
        using (var scope = Fixture.CreateScope(catiProjectAdministrate))
        {
            await SetAssignments_StatusCode_Ok(personsNumber, groupsNumber);
            await AssignCallsToInterviewers(callsNumber);

            var assignmentsList = await GetAssignments_StatusCode_Ok();

            var assignmentsWithCalls = assignmentsList.Where(a => a.AssignedCallsCount > 0).ToList();
            await DeleteCallAssignments_StatusCode_NoContent(assignmentsWithCalls, callsNumber, bulk);
            await DeleteAssignments_StatusCode_NoContent(personsNumber, groupsNumber, bulk);

            AssertAssigmentList(assignmentsList, personsNumber + groupsNumber + callsNumber, groupsNumber, callsNumber);

            assignmentsList = await GetAssignments_StatusCode_Ok();
            AssertAssigmentList(assignmentsList, 0);
        }
    }

    [Theory]
    [InlineData(2, 1, 0)]
    [InlineData(1, 2, 3)]
    [InlineData(4, 3, 4)]
    [InlineData(1, 2, 3, true)]
    [InlineData(4, 3, 4, true)]

    public async Task ReplaceAssignments_ClearAssignments_Success(int personsNumber, int groupsNumber = 0, int callsNumber = 0, bool surveyAssignmentsOnly = false)
    {
        await PrepareSharedContext(10, 10, 10);

        var catiProjectAdministrate = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiProjectAdministrate], _sharedContext);
        using (var scope = Fixture.CreateScope(catiProjectAdministrate))
        {
            await SetAssignments_StatusCode_Ok(personsNumber, 0);
            await AssignCallsToInterviewers(callsNumber);

            var assignmentsList = await GetAssignments_StatusCode_Ok();

            var assignmentsWithCalls = assignmentsList.Where(a => a.AssignedCallsCount > 0).ToList();

            await ReplaceAssignments_StatusCode_NoContent(0, groupsNumber, surveyAssignmentsOnly);

            AssertAssigmentList(assignmentsList, personsNumber + callsNumber, 0, callsNumber);

            assignmentsList = await GetAssignments_StatusCode_Ok();

            var callsNumberAfterReplace = surveyAssignmentsOnly ? callsNumber : 0;
            AssertAssigmentList(assignmentsList, groupsNumber + callsNumberAfterReplace, groupsNumber, callsNumberAfterReplace);

            await ClearAssignments_StatusCode_NoContent();

            assignmentsList = await GetAssignments_StatusCode_Ok();
            AssertAssigmentList(assignmentsList, 0);
        }
    }

    [Theory]
    [InlineData(6, 2, 100, 0, null, null, 8)]
    [InlineData(10, 4, 7, 0, null, null, 7)]
    [InlineData(6, 2, 4, 6, null, null, 2)]
    [InlineData(9, 2, 100, 0, null, "type eq 0", 9)]
    [InlineData(6, 3, 100, 0, null, "personId eq 0", 0)]
    [InlineData(6, 2, 100, 0, "personId", null, 8)]
    [InlineData(6, 7, 100, 0, "personId", "type eq 1", 7)]
    public async Task GetAssignments_WithOdataParams_ExpectedListLength_Success(int personsNumber, int groupsNumber, int top, int skip, string orderby, string filter, int expectedCount)
    {
        await PrepareSharedContext(10, 10, 10);

        var catiProjectAdministrate = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiProjectAdministrate], _sharedContext);
        using (var scope = Fixture.CreateScope(catiProjectAdministrate))
        {
            await SetAssignments_StatusCode_Ok(personsNumber, groupsNumber);
            var assignmentsList = await GetAssignments_StatusCode_Ok(top, skip, orderby, filter);
            await DeleteAssignments_StatusCode_NoContent(personsNumber, groupsNumber);

            AssertAssigmentList(assignmentsList, expectedCount);

            assignmentsList = await GetAssignments_StatusCode_Ok();
            AssertAssigmentList(assignmentsList, 0);
        }
    }
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 3, 3)]
    [InlineData(3, 2, 0)]
    public async Task PrepareListOfIntervieres_Success(int interviewersNumber, int groupsNumber, int newOnes)
    {
        await PrepareSharedContext(10, 10, 10);

        var catiProjectAdministrate = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiProjectAdministrate], _sharedContext);
        using (var scope = Fixture.CreateScope(catiProjectAdministrate))
        {
            var itemsList = new List<Domain.Models.Api.Survey.AssignmentItem >();

            var interviewers = _sharedContext.Persons.Select(p=>p.Value).ToList().Take(interviewersNumber).ToList();
            itemsList.AddRange(interviewers.Select(i => new Domain.Models.Api.Survey.AssignmentItem() { Name = i.Data.Name.ToUpper(), Type = (int)AssignmentItemType.Interviewer }).ToList());

            var groups = _sharedContext.PersonGroups.Select(p => p.Value).ToList().Take(groupsNumber).ToList();
            itemsList.AddRange(groups.Select(i => new Domain.Models.Api.Survey.AssignmentItem() { Name = i.Data.Name.ToLower(), Type = (int)AssignmentItemType.Group }).ToList());

            var newItems = Enumerable.Repeat("New", newOnes)
                .Select((s, i) => $"{s}{i + 1}")
                .ToList();

            itemsList.AddRange(newItems.Select(i => new Domain.Models.Api.Survey.AssignmentItem() { Name = i, Type = null }).ToList());

            var assignmentItemsList = await PrepareToAssignment(itemsList);

            var interviewerItemsNumber = assignmentItemsList.Count(i => i.Id != null && i.Type == (int)AssignmentItemType.Interviewer);
            Assert.Equal(interviewersNumber, interviewerItemsNumber);

            var groupItemsNumber = assignmentItemsList.Count(i => i.Id != null && i.Type == (int)AssignmentItemType.Group);
            Assert.Equal(groupsNumber, groupItemsNumber);

            var newoneItemsNumber = assignmentItemsList.Count(i => i.Id == null && i.Type == null);
            Assert.Equal(newOnes, newoneItemsNumber);

            var allNamesNumber = assignmentItemsList.Count(i => !string.IsNullOrEmpty(i.Name));
            Assert.Equal(itemsList.Count(), allNamesNumber);
        }
    }
    private async Task PrepareSharedContext(int persondNumber, int groupsNumber, int interviewsNumber = 0)
    {
        if (_sharedContext == null)
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey() {
                    Tag = "S1",
                Interviews =
                Enumerable.Repeat("S1.I", interviewsNumber)
                .Select((s, i) => new Interview { Tag = $"{s}{i + 1}", RespondentName= $"testName{i + 1}", TelephoneNumber="1123", ITS = 13, Call = new Call()})
                .ToArray()
                }
                ],
                Persons =
                Enumerable.Repeat("P", persondNumber)
                .Select((s, i) => new Person {Tag = $"{s}{i + 1}", AssignmentsListMode = AssignmentListMode.AssignedCallsOnly })
                .ToArray(),
                PersonGroups =
                Enumerable.Repeat("PG", groupsNumber)
                .Select((s, i) => new PersonGroup {Tag = $"{s}{i + 1}" })
                .ToArray()
            }.CreateAsync(Fixture);
            _sharedContext = context;
        }
    }

    private async Task SetAssignments_StatusCode_Ok(int personsNumber, int groupsNumber, bool bulk = true)
    {
        if (personsNumber + groupsNumber <= 0)
            return;

        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var idsToAssign = GetPersonIdsFromContext(personsNumber, groupsNumber);

        if (bulk)
        {
            var bulkResult = await Fixture.SurveyAssignmentsClient.SetAssignments(projectId, idsToAssign);
            Assert.Equal(HttpStatusCode.OK, bulkResult.StatusCode);
        }
        else
        {
            foreach (var idToAssign in idsToAssign)
            {
                var assignResult = await Fixture.SurveyAssignmentsClient.SetAssignments(projectId, [idToAssign]);
                Assert.Equal(HttpStatusCode.OK, assignResult.StatusCode);
            }
        }
    }

    private async Task DeleteAssignments_StatusCode_NoContent(int personsNumber, int groupsNumber, bool bulk = true)
    {
        if (personsNumber + groupsNumber <= 0)
            return;

        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var idsToDelete = GetPersonIdsFromContext(personsNumber, groupsNumber);

        if (bulk)
        {
            var bulkResult = await Fixture.SurveyAssignmentsClient.DeleteAssignments(projectId, idsToDelete);
            Assert.Equal(HttpStatusCode.NoContent, bulkResult.StatusCode);
        }
        else
        {
            foreach (var idToAssign in idsToDelete)
            {
                var assignResult = await Fixture.SurveyAssignmentsClient.DeleteAssignments(projectId, [idToAssign]);
                Assert.Equal(HttpStatusCode.NoContent, assignResult.StatusCode);
            }
        }
    }

    private async Task DeleteCallAssignments_StatusCode_NoContent(List<Domain.Models.Api.Survey.SurveyAssignmentListItem> assignmentsList, int assignedCallsNumber, bool bulk = true)
    {
        if (assignmentsList.Count == 0 || assignedCallsNumber <= 0)
            return;

        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var idsToDelete = assignmentsList.Take(assignedCallsNumber).Select(el => el.PersonId).ToList();

        if (bulk)
        {
            var bulkResult = await Fixture.SurveyAssignmentsClient.DeleteCallAssignments(projectId, idsToDelete);
            Assert.Equal(HttpStatusCode.NoContent, bulkResult.StatusCode);
        }
        else
        {
            foreach (var idToDelete in idsToDelete)
            {
                var deleteResult = await Fixture.SurveyAssignmentsClient.DeleteCallAssignments(projectId, [idToDelete]);
                Assert.Equal(HttpStatusCode.NoContent, deleteResult.StatusCode);
            }
        }
    }

    private async Task ReplaceAssignments_StatusCode_NoContent(int personsNumber, int groupsNumber, bool surveyAssignmentsOnly = false)
    {
        if (personsNumber + groupsNumber <= 0)
            return;

        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var idsToAssign = GetPersonIdsFromContext(personsNumber, groupsNumber);

        var result = await Fixture.SurveyAssignmentsClient.ReplaceAssignments(projectId, idsToAssign, surveyAssignmentsOnly);
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
    }

    private async Task ClearAssignments_StatusCode_NoContent()
    {
        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var result = await Fixture.SurveyAssignmentsClient.DeleteAssignments(projectId, new List<int>());
        Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
    }

    private void AssertAssigmentList(List<Domain.Models.Api.Survey.SurveyAssignmentListItem> assignmentsList, int expectedNumber, int expectedGroupsNumber = 0, int expectedCallsNumber = 0)
    {
        Assert.Equal(expectedNumber, assignmentsList.Count());

        if (expectedGroupsNumber > 0)
        {
            Assert.Equal(expectedGroupsNumber, assignmentsList.Where(a => a.Type == (int)AssignmentType.Group).ToList().Count());
        }

        if (expectedCallsNumber > 0)
        {
            var assignmentsWithCallsNumber = assignmentsList.Where(a => a.AssignedCallsCount > 0).Count();
            Assert.Equal(expectedCallsNumber, assignmentsWithCallsNumber);
        }
    }

    private async Task<List<Domain.Models.Api.Survey.SurveyAssignmentListItem>> GetAssignments_StatusCode_Ok(int top = 100, int skip = 0, string orderby = null, string filter = null)
    {
        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var res = await Fixture.SurveyAssignmentsClient.GetAssignments(projectId, top, skip, orderby, filter);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        return res.Content.Items.ToList();
    }

    private async Task<List<Domain.Models.Api.Survey.AssignmentItem>> PrepareToAssignment(List<Domain.Models.Api.Survey.AssignmentItem> input)
    {
        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var res = await Fixture.SurveyAssignmentsClient.PrepareToAssign(input);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        return res.Content.ToList();
    }

    private async Task AssignCallsToInterviewers(int assignCallsNumber)
    {
        if (assignCallsNumber <= 0)
            return;

        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        for (int i = 0; i < assignCallsNumber; i++)
        {
            var interviewerId = _sharedContext.Persons[$"P{i + 1}"].Id;
            var interviewId = _sharedContext.Interviews[$"S1.I{i + 1}"].Id;
            await _interviewerQueries.AssignCallToInterviewer(_sharedContext.Company.Id, interviewerId, survey.SurveyId, interviewId);
        }
    }

    private List<int> GetPersonIdsFromContext(int personsNumber, int groupsNumber)
    {
        var survey = _sharedContext.Surveys["S1"];
        var projectId = survey.Data.ProjectId;

        var result = Enumerable.Repeat("P", personsNumber)
                .Select((s, i) => $"{s}{i + 1}").Select(tag => _sharedContext.Persons[tag].Id)
                .ToList();

        if (groupsNumber > 0)
        {
            var personGroupIds = Enumerable.Repeat("PG", groupsNumber)
                .Select((s, i) => $"{s}{i + 1}").Select(tag => _sharedContext.PersonGroups[tag].Id)
                .ToArray();

            result.AddRange(personGroupIds);
        }
        return result;
    }
}