using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

//test collection for tests what change some system settings, company settings,
//callHistory custom fiedls, etc. which may affect another tests
//it's important to use Isolated = true flag
//it's important to log out all interviewers which were logged in during the test
[CollectionDefinition(TestCollections.IsolatedTests)]
public class IsolatedTestCompanyCollection: ICollectionFixture<IsolatedTestCompanyCollectionFixture>
{
    
}