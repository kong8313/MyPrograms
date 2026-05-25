using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests
{
    public class DatabaseLockServiceTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        private readonly ILogger _logger;
        private readonly IDatabaseAppLockQueries _databaseAppLockQueries;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public DatabaseLockServiceTest(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
            _databaseAppLockQueries = GetService<IDatabaseAppLockQueries>();
            _sqlConnectionProvider = GetService<ISqlConnectionProvider>();
            _logger = GetService<ILogger<DatabaseLockServiceTest>>();
        }

        [Fact]
        public async Task CreatePeriodicalLock_LocksWithDifferentNamesCanBeSetDuringLockPeriod_LocksWithTheSameNameCannotDuringPeriodButCanAfter()
        {
            var lockTime = TimeSpan.FromSeconds(2);
            await using (var dbLock = DatabaseLockService.CreatePeriodicalLock(
                _databaseAppLockQueries, _logger, _sqlConnectionProvider, "CreatePeriodicalLockTest", "DatabaseLockServiceTest", lockTime))
            {
                var isLocked = await dbLock.TryEnterLock();
                Assert.True(isLocked);
            }

            await using (var dbLock = DatabaseLockService.CreatePeriodicalLock(
                _databaseAppLockQueries, _logger, _sqlConnectionProvider, "CreatePeriodicalLockTest_AnotherLock", "DatabaseLockServiceTest", lockTime))
            {
                var isLocked = await dbLock.TryEnterLock();
                Assert.True(isLocked);
            }

            await using (var dbLock = DatabaseLockService.CreatePeriodicalLock(
                _databaseAppLockQueries, _logger, _sqlConnectionProvider, "CreatePeriodicalLockTest", "DatabaseLockServiceTest", TimeSpan.FromSeconds(100)))
            {
                var isLocked = await dbLock.TryEnterLock();
                Assert.False(isLocked);
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100));

            await using (var dbLock = DatabaseLockService.CreatePeriodicalLock(
                _databaseAppLockQueries, _logger, _sqlConnectionProvider, "CreatePeriodicalLockTest", "DatabaseLockServiceTest", TimeSpan.FromMilliseconds(50)))
            {
                var isLocked = await dbLock.TryEnterLock();
                Assert.True(isLocked);
            }
        }

        [Fact]
        public async Task Run3TasksWithDbLock_TwoWithTheSameName_OnlyTwoLocksAreSuccessful()
        {
            var dbLocks = new DatabaseLockService[3];
            var locks = new bool[3];

            var resourceName = "PeriodicalLockTest_" + Guid.NewGuid();
            var lockTime = TimeSpan.FromSeconds(2);

            dbLocks[0] = DatabaseLockService.CreatePeriodicalLock(
                    _databaseAppLockQueries, _logger, _sqlConnectionProvider, resourceName, "DatabaseLockServiceTest", lockTime);
            locks[0] = await dbLocks[0].TryEnterLock();

            dbLocks[1] = DatabaseLockService.CreatePeriodicalLock(
                    _databaseAppLockQueries, _logger, _sqlConnectionProvider, resourceName + "_OtherName", "DatabaseLockServiceTest", lockTime);
            locks[1] = await dbLocks[1].TryEnterLock();

            dbLocks[2] = DatabaseLockService.CreatePeriodicalLock(
                    _databaseAppLockQueries, _logger, _sqlConnectionProvider, resourceName, "DatabaseLockServiceTest", lockTime);
            locks[2] = await dbLocks[2].TryEnterLock();

            await dbLocks[0].DisposeAsync();
            await dbLocks[1].DisposeAsync();
            await dbLocks[2].DisposeAsync();

            Assert.True(locks[0]);
            Assert.True(locks[1]);
            Assert.False(locks[2]);
        }
    }
}
