using System;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Newtonsoft.Json;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class InterviewerConcurrencyReportTests : IntegrationTestBase<InterviewerConcurrencyReportFixture>, IClassFixture<InterviewerConcurrencyReportFixture>
    {
        public InterviewerConcurrencyReportTests(InterviewerConcurrencyReportFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture) {}

        [Fact]
        public async Task BuildReport()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var interviewerConcurrencyReportService = Fixture.InterviewerConcurrencyReportService;

                string fromDate = DateTime.Now.AddDays(-7).ToString("d");
                string toDate = DateTime.Now.ToString("d");

                var response = await interviewerConcurrencyReportService.BuildReport(fromDate, toDate);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var responseContent = await response.Content.ReadAsStringAsync();
                var status = JsonConvert.DeserializeObject<InterviewerConcurrencyReport>(responseContent);

                Assert.NotNull(status);
            }
        }
    }
}
