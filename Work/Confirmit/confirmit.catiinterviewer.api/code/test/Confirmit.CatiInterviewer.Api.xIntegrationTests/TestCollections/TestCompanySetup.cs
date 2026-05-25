using Confirmit.CatiInterviewer.Api.xIntegrationTests;
using Xunit;

//initializes test company for not dialer specific tests for each test run
//removes test company after all tests are finished
[assembly: AssemblyFixture(typeof(TestCompanySetupFixture))]
