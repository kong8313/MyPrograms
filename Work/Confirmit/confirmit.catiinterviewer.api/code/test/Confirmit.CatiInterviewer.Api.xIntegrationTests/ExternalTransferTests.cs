using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class ExternalTransferTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public ExternalTransferTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetExternalTransferList_NumbersWithDifferentCountOfAssign_ResultIsCorrect()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview() { Tag = "S1.I1" } }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1",
                    },
                    new Survey
                    {
                        Tag = "S3", Assigns = "P1",
                    },
                },
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
                ExternalNumbers = new[]
                {
                    new ExternalNumber() { Tag = "EN1", Phone = "111111", Description = "Desc for 111111", Assigns = "S1,S2,S3" }, //+1
                    new ExternalNumber() { Tag = "EN2", Phone = "222222", Description = "Desc for 222222", Assigns = "S1,S2" }, //+1
                    new ExternalNumber() { Tag = "EN3", Phone = "333333", Description = "Desc for 333333", Assigns = "S2" },
                    new ExternalNumber() { Tag = "EN4", Phone = "444444", Description = "Desc for 444444", Assigns = "S3,S1" } //+1
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitInterviewingStateAsync();

                var response = await GetExternalTransferTargets(scope);

                Assert.Equal(3, response.Count);
            }
        }

        private async Task<List<ExternalTransferTarget>> GetExternalTransferTargets(IServiceScope scope)
        {
            var response = await scope.GetService<IInterviewerApi>().GetExternalTransferTargetsAsync();
            Assert.NotNull(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var externalTransferTargets = JsonSerializer.Deserialize<List<ExternalTransferTarget>>(content, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new OperationDataJsonConverter() }
            });

            return externalTransferTargets;
        }
    }
}