using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class InterviewerProductivityReportSsSpecificFixture : InterviewerProductivityReportFixture
{
    protected override CatiTestCompany TestCompany => CatiTestCompany.WithSystemSettings;
}