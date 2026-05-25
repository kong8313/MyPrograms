using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class SampleStatusSummaryFixture : FixtureImp
{
    private readonly FiltersQueries _filtersQueries = new();

    public ISampleStatusSummary SampleStatusSummaryService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            SampleStatusSummaryService = scope.GetService<ISampleStatusSummary>();
        }
    }

    public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
    }

    public async Task DeleteCall(int companyId, int surveyId, int interviewId)
    {
        using var con = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var sql = "DELETE FROM BvSvySchedule WHERE SurveySid = @SurveyId AND InterviewId = @InterviewId";
        await con.ExecuteAsync(sql, param: new {
            SurveyId = surveyId,
            InterviewId = interviewId
        });
    }

    public async Task<int> AddFilter(int companyId, BvFilters filter)
    {
        return await _filtersQueries.AddFilter(companyId, filter);
    }

    public async Task AddFilterField(int companyId, BvFilterFields filterField)
    {
        await _filtersQueries.AddFilterField(companyId, filterField);
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<ISampleStatusSummary>(BaseUri, false);
    }
}