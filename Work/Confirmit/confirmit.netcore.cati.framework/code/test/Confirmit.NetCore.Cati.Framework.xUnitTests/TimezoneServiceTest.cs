using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs;
using Xunit;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests
{
    public class TimezoneServiceTest
    {
        [Fact]
        public async Task TimeCanBeConvertedToLocalTimezoneForAllSystemTimezones()
        {
            (TimezoneService service, TimezoneRepositoryStub repositoryStub) = GetTimezoneService();
            
            repositoryStub.AddSystemTimezones();

            var timezoneIds = repositoryStub.Timezones.Select(x => x.Key);

            foreach (var timezoneId in timezoneIds)
            {
                var time = DateTime.UtcNow;
                var end = time.AddYears(1);

                while (time < end)
                {
                    await service.ConvertTimeFromUtc(1, timezoneId, time);
                    
                    time = time.AddHours(1);
                }
            }
        }
        
        [Fact]
        public async Task TimeCanBeConvertedToUtcForAllSystemTimezones()
        {
            (TimezoneService service, TimezoneRepositoryStub repositoryStub) = GetTimezoneService();
            
            repositoryStub.AddSystemTimezones();

            var timezoneIds = repositoryStub.Timezones.Select(x => x.Key);

            foreach (var timezoneId in timezoneIds)
            {
                var time = DateTime.Now;
                var end = time.AddYears(1);

                while (time < end)
                {
                    try
                    {
                        await service.ConvertTimeToUtc(1, timezoneId, time);
                    }
                    catch (NotSupportedException)
                    {
                        // Makes sure that all NotSupportedExceptions are for times invalid is a specific timezone
                        Assert.False((await service.GetTimezoneInfo(1, timezoneId)).IsInvalidTime(time));
                    }
                    
                    time = time.AddHours(1);
                }
            }
        }

        [Fact]
        public async Task DifferenceFromUtcCountedCorrectly()
        {
            (TimezoneService service, TimezoneRepositoryStub repositoryStub) = GetTimezoneService();

            repositoryStub.Add(new CustomTimezone(1, "tz1", 60, DaylightType.Disable, "tz1", null, 0, 0,
                "tz1", null, 0, 0));

            repositoryStub.Add(new CustomTimezone(2, "tz2", 120, DaylightType.Disable, "tz2", null, 0, 0,
                "tz2", null, 0, 0));

            var timezones = repositoryStub.Timezones.Values;

            foreach (var timezone in timezones)
            {
                var dif1 = service.GetDifferenceFromUtc(timezone);
                var dif2 = await service.GetDifferenceFromUtc(1, timezone.Id);

                Assert.Equal(timezone.Bias, Convert.ToInt32(dif1.TotalMinutes));
                Assert.Equal(timezone.Bias, Convert.ToInt32(dif2.TotalMinutes));
            }
        }
        
        [Fact]
        public async Task ExceptionWhenConvertingTimeForNonExistingTimezone()
        {
            (TimezoneService service, TimezoneRepositoryStub repositoryStub) = GetTimezoneService();

            repositoryStub.Add(new CustomTimezone(1, "Invalid1", 0, DaylightType.Absolute, "Invalid1", null, 0, 0,
                "Invalid1", null, 0, -60));
            
            repositoryStub.Add(new CustomTimezone(2, "Invalid2", 0, DaylightType.Relative, "Invalid2", null, 0, 0,
                "Invalid2", null, 0, -60));

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ConvertTimeFromUtc(1, 1, DateTime.UtcNow));
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ConvertTimeFromUtc(1, 2, DateTime.UtcNow));
        }
        
        [Fact]
        public async Task ExceptionWhenConvertingTimeForTimezoneWithInvalidDstTransitionData()
        {
            (TimezoneService service, _) = GetTimezoneService();

            await Assert.ThrowsAsync<ArgumentException>(() => service.ConvertTimeFromUtc(1, 1234, DateTime.UtcNow));
        }

        private (TimezoneService, TimezoneRepositoryStub) GetTimezoneService()
        {
            var timezoneRepositoryStub = new TimezoneRepositoryStub();
            return (new TimezoneService(new MemoryCacheStub(), timezoneRepositoryStub, new CallCenterRepositoryStub()), timezoneRepositoryStub);
        }
    }
}
