using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class InterviewerProductivityReportFixture : FixtureImp
{
    public IInterviewerProductivityReport InterviewerProductivityReportService { get; set; }
    public IInterviewerProductivityReportTemplate InterviewerProductivityReportTemplateService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            InterviewerProductivityReportService = scope.GetService<IInterviewerProductivityReport>();
            InterviewerProductivityReportTemplateService = scope.GetService<IInterviewerProductivityReportTemplate>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<IInterviewerProductivityReport>(BaseUri, false);
        services.AddConfirmitClient<IInterviewerProductivityReportTemplate>(BaseUri, false);
    }

    public async Task<IUserContext> CreateUserContextWithReportsAndCallCentersPermissions(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseReports, SystemPermissions.SystemCatiSuperviseCallCenter], context, false);
    }
    
    public async Task<IUserContext> CreateUserContextWithReportsPermission(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseReports], context, false);
    }
    
    

    public async Task AddInterviewerLoginHistoryRecord(int companyId, int interviewerId, DateTime startTime, DateTime endTime, string dialTypeId = "")
    {
        using (var conn = _sqlConnectionProvider.ConfirmlogConnection)
        {
            var sql = $@"INSERT INTO CatiInterviewerSessionHistory( CompanyId, CallCenterId, InterviewerId, LoginTime, LogoutTime{(string.IsNullOrEmpty(dialTypeId) ? "" : ", [DialTypeId]")}) 
                VALUES( @CompanyId, 1, @InterviewerId, @StartTime, @EndTime{(string.IsNullOrEmpty(dialTypeId) ? "" : ", @DialTypeId")})";

            await conn.ExecuteAsync(sql, new {
                CompanyId = companyId,
                InterviewerId = interviewerId,
                StartTime = startTime,
                EndTime = endTime,
                DialTypeId = dialTypeId
            });
        }
    }
}