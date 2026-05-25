using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class FiltersTests : IntegrationTestBase<FiltersFixture>, IClassFixture<FiltersFixture>
{
    private readonly FiltersQueries _filtersQueries;

    public FiltersTests(ITestOutputHelper outputHelper, FiltersFixture fixture) : base(outputHelper, fixture)
    {
        _filtersQueries = new FiltersQueries();
    }

    private static SharedSurvey SharedSurvey = new SharedSurvey() { DialingMode = DialingMode.Automatic };

    [Fact]
    public async Task GetFilters_CorrectDataExpected()
    {
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(SharedSurvey) {
                    Tag = "S1"
                }
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        await _filtersQueries.AddFilter(context.Company.Id, $"testFilter1ForSurvey{context.Surveys["S1"].ProjectId}", "test filter", 1, 0, 0);
        await _filtersQueries.AddFilter(context.Company.Id, $"testFilter2ForSurvey{context.Surveys["S1"].ProjectId}", "test filter", 1, context.Surveys["S1"].SurveyId, 0);
        await _filtersQueries.AddFilter(context.Company.Id, $"testFilter3ForSurvey{context.Surveys["S1"].ProjectId}", "test filter", 1, context.Surveys["S1"].SurveyId, 0);
        await _filtersQueries.AddFilter(context.Company.Id, $"testFilter4ForSurvey{context.Surveys["S1"].ProjectId}", "test filter", 1, context.Surveys["S1"].SurveyId, 1);

        using (Fixture.CreateScope(user))
        {
            var resp = await Fixture.FiltersService.GetFilters(context.Surveys["S1"].ProjectId, true);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var filters = resp.Content.ToList();
            Assert.True(filters.Count >= 3);
            Assert.Contains(filters, x => x.Name == $"testFilter1ForSurvey{context.Surveys["S1"].ProjectId}");
            Assert.Contains(filters, x => x.Name == $"testFilter2ForSurvey{context.Surveys["S1"].ProjectId}");
            Assert.Contains(filters, x => x.Name == $"testFilter3ForSurvey{context.Surveys["S1"].ProjectId}");
            Assert.DoesNotContain(filters, x => x.Name == $"testFilter4ForSurvey{context.Surveys["S1"].ProjectId}");
            Assert.All(filters, f => Assert.True(f.IsApplicable));

            resp = await Fixture.FiltersService.GetFilters(context.Surveys["S1"].ProjectId, false);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            filters = resp.Content.ToList();
            Assert.Equal(2, filters.Count);
            Assert.Contains(filters, x => x.Name == $"testFilter2ForSurvey{context.Surveys["S1"].ProjectId}");
            Assert.Contains(filters, x => x.Name == $"testFilter3ForSurvey{context.Surveys["S1"].ProjectId}");
        }
    }

    [Fact]
    public async Task GetFilters_WithMode_MarksCallFieldFilterAsNotApplicableForSuspendedView()
    {
        var context = await new TestData
        {
            Surveys =
            [
                new Survey(SharedSurvey) {
                    Tag = "S1"
                }
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        var interviewFilterId = await _filtersQueries.AddFilter(context.Company.Id, $"interviewFilter{context.Surveys["S1"].ProjectId}", "interview filter", 1, context.Surveys["S1"].SurveyId, 0);
        await _filtersQueries.AddFilterField(context.Company.Id, new BvFilterFields
        {
            FilterSid = interviewFilterId,
            Table = (int)TableTypes.Interview,
            Column = "TelephoneNumber",
            Type = 0,
            Sign = 1,
            Value = "123",
            IsNeedCast = false
        });

        var callFilterId = await _filtersQueries.AddFilter(context.Company.Id, $"callFilter{context.Surveys["S1"].ProjectId}", "call filter", 1, context.Surveys["S1"].SurveyId, 0);
        await _filtersQueries.AddFilterField(context.Company.Id, new BvFilterFields
        {
            FilterSid = callFilterId,
            Table = (int)TableTypes.Call,
            Column = "Priority",
            Type = 0,
            Sign = 1,
            Value = "1",
            IsNeedCast = false
        });

        using (Fixture.CreateScope(user))
        {
            var resp = await Fixture.FiltersService.GetFilters(context.Surveys["S1"].ProjectId, false, QueryType.Scheduled);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            var filters = resp.Content.ToList();
            var interviewFilter = filters.FirstOrDefault(x => x.Name == $"interviewFilter{context.Surveys["S1"].ProjectId}");
            var callFilter = filters.FirstOrDefault(x => x.Name == $"callFilter{context.Surveys["S1"].ProjectId}");
            Assert.NotNull(interviewFilter);
            Assert.NotNull(callFilter);
            Assert.True(interviewFilter.IsApplicable);
            Assert.True(callFilter.IsApplicable);

            resp = await Fixture.FiltersService.GetFilters(context.Surveys["S1"].ProjectId, false, QueryType.Suspended);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            filters = resp.Content.ToList();
            interviewFilter = filters.FirstOrDefault(x => x.Name == $"interviewFilter{context.Surveys["S1"].ProjectId}");
            callFilter = filters.FirstOrDefault(x => x.Name == $"callFilter{context.Surveys["S1"].ProjectId}");
            Assert.NotNull(interviewFilter);
            Assert.NotNull(callFilter);
            Assert.True(interviewFilter.IsApplicable);
            Assert.Null(interviewFilter.IncompatibilityReason);
            Assert.Null(interviewFilter.NotApplicableFields);
            Assert.False(callFilter.IsApplicable);
            Assert.Equal(nameof(AdvancedFilterIncompatibilityReasons.FieldsNotSupportedByView), callFilter.IncompatibilityReason);
            Assert.NotNull(callFilter.NotApplicableFields);
            Assert.Contains("Priority", callFilter.NotApplicableFields);
        }
    }

    [Fact]
    public async Task GetShiftTypes_WorksCorrectly()
    {
        var shiftId1 = (int)(DateTime.Now.Ticks % 10000000);
        var shiftId2 = (int)(DateTime.Now.Ticks % 10000000);

        var context = await new TestData
        {
            Surveys =
            [
                new Survey(SharedSurvey) {
                        Tag = "S1",
                        Open = false,
                        SchedulingScript = "SS1",
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 16, Call = new Call() { State = CallState.Scheduled } }
                        ]
                    }
            ],
            SchedulingScripts =
            [
                new SchedulingScript { Tag = "SS1", Shifts = [new Shift(shiftId1, shiftId1, "0.00:00:00", "0.23:59:59")]},
                new SchedulingScript { Tag = "SS2", Shifts = [new Shift(shiftId2, shiftId2, "1.00:00:00", "1.23:59:59")]}
            ],
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        using (Fixture.CreateScope(user))
        {
            var shiftTypes = await Fixture.FiltersService.GetSurveyShiftTypes(context.Surveys["S1"].ProjectId);
            Assert.Equal(3, shiftTypes.Count());
        }
    }
}
