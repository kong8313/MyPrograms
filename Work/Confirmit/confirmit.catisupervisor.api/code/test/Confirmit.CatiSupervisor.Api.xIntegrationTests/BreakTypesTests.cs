using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class BreakTypesTests : IntegrationTestBase<BreakTypesFixture>, IClassFixture<BreakTypesFixture>
    {
        public BreakTypesTests(ITestOutputHelper outputHelper, BreakTypesFixture fixture) : base(outputHelper, fixture)
        {
        }

        public class BreakTypesTestData : IEnumerable<object[]>
        {
            public IEnumerator<object[]> GetEnumerator()
            {
                yield return
                [
                    new BvBreakType()
                     {
                         Name = BuildBreakTypeName,
                         Description = "Test break type description",
                         IsPaid = true,
                         RedThreshold = 10,
                         YellowThreshold = 10,
                     }
                ];
                yield return
                [
                    new BvBreakType()
                {
                    Name = BuildBreakTypeName,
                    Description = "Test break type description",
                    IsPaid = true,
                 }
                ];
                yield return
                [
                    new BvBreakType()
                {
                    Name = BuildBreakTypeName,
                    Description = "Test break type description",
                    IsPaid = false,
                    RedThreshold = 10,
                    YellowThreshold = 10,
                }
                ];
            }
            // till we dont delete break types yet we create break types with unic name each time
            private string BuildBreakTypeName => $"BTN_{DateTime.Now.Ticks}";
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }


        [Theory]
        [ClassData(typeof(BreakTypesTestData))]
        public async Task Add_BreakType(BvBreakType breakType)
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {

                await Fixture.BreakTypesService.AddBreakType(breakType);
                var breakTypes = await Fixture.BreakTypesService.GetAllBreakTypes();

                var newBreakType = breakTypes.Content.FirstOrDefault(b => b.Name == breakType.Name);

                Assert.Equal(breakType.Name, newBreakType.Name);
                Assert.Equal(breakType.Description, newBreakType.Description);
                Assert.Equal(breakType.IsPaid, newBreakType.IsPaid);
                Assert.Equal(breakType.RedThreshold, newBreakType.RedThreshold);
                Assert.Equal(breakType.YellowThreshold, newBreakType.YellowThreshold);
            }
        }
    }
}
