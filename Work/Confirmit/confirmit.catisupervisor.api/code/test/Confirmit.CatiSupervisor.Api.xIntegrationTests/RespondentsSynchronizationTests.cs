using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Newtonsoft.Json;
using Xunit;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class RespondentsSynchronizationTests : IntegrationTestBase<RespondentsSynchronizationFixture>, IClassFixture<RespondentsSynchronizationFixture>
    {
        public RespondentsSynchronizationTests(RespondentsSynchronizationFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetSynchronizationStatus()
        {
            var context = await new TestData()
            {
                Surveys =
                [
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = [new Interview(){ Tag = "S1.I1" }]
                    }
                ],
                Persons = [new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic }],
            }.CreateAsync(Fixture);

            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var respondentsService = Fixture.RespondentsService;
                var response = await respondentsService.GetSynchronizationStatus(context.Surveys["S1"].Data.ProjectId);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var responseContent = await response.Content.ReadAsStringAsync();
                var status = JsonConvert.DeserializeObject<RespondentsSynchronizationState>(responseContent);

                Assert.NotNull(status);
            }
        }

        [Fact(Skip = "Skip")]
        public async Task StartSynchronization_CheckAsyncOperation()
        {
            var context = await new TestData()
            {
                Surveys =
                [
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = [new Interview(){ Tag = "S2.I1" }]
                    }
                ],
                Persons = [new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic }],
            }.CreateAsync(Fixture);

            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                scope.GetService<TestContextProvider>().Context = context;

                var respondentsService = Fixture.RespondentsService;
                var asyncOperationsService = Fixture.AsyncOperationsService;

                var response = await respondentsService.SynchronizeRespondents(context.Surveys["S2"].Data.ProjectId);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var responseContent = await response.Content.ReadAsStringAsync();
                var synchronizationOperation = JsonConvert.DeserializeObject<BvAsyncOperationQueue>(responseContent);

                Assert.NotNull(synchronizationOperation);
                
                var queuedOperation = await asyncOperationsService.GetAsyncOperation(synchronizationOperation.Id);

                Assert.NotNull(queuedOperation);
                Assert.Equal(synchronizationOperation.Id, queuedOperation.Id);
            }
        }
    }
}
