using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using xRetry;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class TimeZonesTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public TimeZonesTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetTimezonesList_CorrectDataExpected()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            //login
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {

                var api = scope.GetService<IInterviewerApi>();

                var timezones = await api.GetTimezonesAsync();
                Assert.NotEmpty(timezones);
                var timezone = timezones.Where(x => x.Id == 1).Single();
                Assert.NotNull(timezone);
                Assert.Equal(1, timezone.Id);
                var bias = await scope.GetService<ITimezoneService>().GetDifferenceFromUtc(context.Company.Id, timezone.Id);
                Assert.Equal(Convert.ToInt32(bias.TotalMinutes), timezone.Bias);
                Assert.Equal("(GMT+00:00) Dublin, Edinburgh, Lisbon, London", timezone.Name);
            }
        }


        [Fact]
        public async Task GetTimeInTimezone_CorrectDataExpected()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            int timezoneId = 20;

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var timezones = await scope.GetService<IInterviewerApi>().GetTimezonesAsync();
                if (!timezones.Any(x => x.Id == timezoneId))
                {
                    using var connection = scope.GetService<ISqlConnectionProvider>().GetConnectionForSpecificCompany(context.Company.Id);
                    await connection.ExecuteAsync("BvSpTimezone_Activate", commandType: System.Data.CommandType.StoredProcedure,
                        param: new
                        {
                            TzID = timezoneId
                        });
                }

                var api = scope.GetService<IInterviewerApi>();
                var date = "2024-06-03T06:00:00.0000000Z";
                var response = await api.GetTimeInTimezoneAsync(timezoneId, date, true);
                var dateInTimezone = JsonConvert.DeserializeObject<string>(response);

                var expectedDateInTimezone = "2024-06-03T02:00:00.0000000Z";
                Assert.Equal(expectedDateInTimezone, dateInTimezone);

                response = await api.GetTimeInTimezoneAsync(timezoneId, dateInTimezone);
                var dateInTimezoneConvertedBack = JsonConvert.DeserializeObject<string>(response);

                var expectedDateConvertedBack = "2024-06-03T06:00:00.0000000";
                Assert.Equal(expectedDateConvertedBack, dateInTimezoneConvertedBack);
            }
        }
    }
}
