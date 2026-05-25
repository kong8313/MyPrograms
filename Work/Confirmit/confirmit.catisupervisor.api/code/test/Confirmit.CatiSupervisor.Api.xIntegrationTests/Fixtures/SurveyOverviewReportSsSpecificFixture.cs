using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class SurveyOverviewReportSsSpecificFixture : SurveyOverviewReportFixture
{
    protected override CatiTestCompany TestCompany => CatiTestCompany.WithSystemSettings;
}