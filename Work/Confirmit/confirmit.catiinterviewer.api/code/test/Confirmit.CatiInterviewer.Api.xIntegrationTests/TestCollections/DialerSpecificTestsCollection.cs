using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

//all tests using dialers should be in this collection
//it runs tests continuosly in a separate company
//also it removes company after all tests are finished
[CollectionDefinition(TestCollections.DialerSpecificTests)]
public class DialerSpecificTestsCollection: ICollectionFixture<DialerSpecificTestsCollectionFixture>
{
    
}