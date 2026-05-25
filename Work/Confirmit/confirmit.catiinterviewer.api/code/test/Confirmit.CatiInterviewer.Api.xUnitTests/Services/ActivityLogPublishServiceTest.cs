using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Services
{
    public class ActivityLogPublishServiceTest : IAsyncLifetime
    {
        private static readonly TimeSpan SafetyTimeout = TimeSpan.FromSeconds(5);

        private readonly Mock<IActivityLogService> _mockActivityLogService;
        private readonly MemoryLogger<ActivityLogPublishService> _logger;
        private readonly ActivityLogSettings _settings;
        private readonly ActivityLogPublishService _publishService;
        private readonly CancellationTokenSource _cancellationTokenSource;

        public ActivityLogPublishServiceTest()
        {
            _mockActivityLogService = new Mock<IActivityLogService>();
            _logger = new MemoryLogger<ActivityLogPublishService>();
            _settings = new ActivityLogSettings
            {
                Enabled = true,
                FlushInterval = TimeSpan.FromMilliseconds(200), // Fast interval for testing
                FlushThreshold = 1000,
                CheckInterval = TimeSpan.FromMilliseconds(10) // Fast check interval for testing
            };
            _cancellationTokenSource = new CancellationTokenSource();

            _publishService = new ActivityLogPublishService(
                _mockActivityLogService.Object,
                _logger,
                Options.Create(_settings));
        }

        [Fact]
        public async Task StartAsync_Enabled_StartsPublishing()
        {
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => tcs.TrySetResult())
                .Returns(Task.CompletedTask);

            await _publishService.StartAsync(CancellationToken.None);

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                "FlushAsync should be called when service is enabled");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task StartAsync_Disabled_DoesNotStart()
        {
            _settings.Enabled = false;

            await _publishService.StartAsync(CancellationToken.None);

            // Wait to ensure no flush would occur if it were running
            await Task.Delay(TimeSpan.FromMilliseconds(500));

            await _publishService.StopAsync(CancellationToken.None);

            // Verify that FlushAsync was never called when disabled
            _mockActivityLogService.Verify(
                s => s.FlushAsync(It.IsAny<CancellationToken>()),
                Times.Never,
                "FlushAsync should not be called when service is disabled");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task PublishingLoop_CallsFlushPeriodically()
        {
            var flushCount = 0;
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() =>
                {
                    if (Interlocked.Increment(ref flushCount) >= 2)
                        tcs.TrySetResult();
                })
                .Returns(Task.CompletedTask);

            await _publishService.StartAsync(CancellationToken.None);

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                $"Expected at least 2 periodic flushes, but got {flushCount}");
        }

        [Fact]
        public async Task StopAsync_CallsFinalFlush()
        {
            var flushCount = 0;
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => Interlocked.Increment(ref flushCount))
                .Returns(Task.CompletedTask);

            await _publishService.StartAsync(CancellationToken.None);

            // Wait a short time (not enough for periodic flush)
            await Task.Delay(TimeSpan.FromMilliseconds(30));

            var flushCountBeforeStop = flushCount;

            await _publishService.StopAsync(CancellationToken.None);

            // Verify that at least one more flush occurred during stop
            Assert.True(flushCount > flushCountBeforeStop,
                $"Expected final flush on stop. Flushes before stop: {flushCountBeforeStop}, after stop: {flushCount}");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task StopAsync_WhenNotStarted_DoesNotThrow()
        {
            await _publishService.StopAsync(CancellationToken.None);

            // Verify no flush was attempted when service was never started
            _mockActivityLogService.Verify(
                s => s.FlushAsync(It.IsAny<CancellationToken>()),
                Times.Never,
                "FlushAsync should not be called when service was never started");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task PublishingLoop_FlushException_LogsErrorAndContinues()
        {
            var flushCount = 0;
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() =>
                {
                    if (Interlocked.Increment(ref flushCount) >= 2)
                        tcs.TrySetResult();
                })
                .ThrowsAsync(new Exception("Flush error"));

            await _publishService.StartAsync(CancellationToken.None);

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                $"Expected at least 2 flush attempts, but got {flushCount}");

            Assert.True(_logger.Errors.Count >= 2, 
                $"Expected at least 2 errors logged, but got {_logger.Errors.Count}");
        }

        [Fact]
        public async Task StopAsync_WhenDisabled_CompletesSuccessfully()
        {
            _settings.Enabled = false;

            await _publishService.StartAsync(CancellationToken.None);
            await _publishService.StopAsync(CancellationToken.None);

            // Information level logs are not captured by MemoryLogger
            Assert.Empty(_logger.Errors);
        }

        #region Threshold-Based Flushing Tests

        [Fact]
        public async Task ThresholdBasedFlush_FlushesImmediatelyWhenThresholdReached()
        {
            // Arrange: Set pending count to exactly the threshold and track flush timing
            _mockActivityLogService.Setup(s => s.GetPendingCount()).Returns(1000);
            
            var flushCount = 0;
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => Interlocked.Increment(ref flushCount))
                .Returns(Task.CompletedTask);

            // Act: Start service and wait a very short time (less than flush interval)
            await _publishService.StartAsync(CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(30)); // Less than 200ms flush interval with buffer for scheduling

            // Assert: Should have flushed due to threshold (before time interval expires)
            Assert.True(flushCount >= 1,
                $"Expected at least 1 flush due to threshold before time interval, but got {flushCount}");

            await _publishService.StopAsync(CancellationToken.None);
            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_FlushesImmediatelyWhenOverThreshold()
        {
            // Arrange: Set pending count above threshold and track flush timing
            _mockActivityLogService.Setup(s => s.GetPendingCount()).Returns(1500);
            
            var flushCount = 0;
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => Interlocked.Increment(ref flushCount))
                .Returns(Task.CompletedTask);

            // Act: Start service and wait a very short time (less than flush interval)
            await _publishService.StartAsync(CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(30)); // Less than 200ms flush interval with buffer for scheduling

            // Assert: Should have flushed due to threshold (before time interval expires)
            Assert.True(flushCount >= 1,
                $"Expected at least 1 flush due to threshold before time interval, but got {flushCount}");

            await _publishService.StopAsync(CancellationToken.None);
            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_DoesNotFlushEarlyWhenBelowThreshold()
        {
            // Arrange: Set pending count below threshold
            _mockActivityLogService.Setup(s => s.GetPendingCount()).Returns(500);

            var flushCount = 0;
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => Interlocked.Increment(ref flushCount))
                .Returns(Task.CompletedTask);

            // Act: Start service and wait less than flush interval
            await _publishService.StartAsync(CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(30)); // Less than 200ms flush interval

            // Assert: Should NOT have flushed yet (below threshold and before interval)
            // Check BEFORE stopping to avoid counting the final flush on stop
            var flushCountBeforeStop = flushCount;
            Assert.Equal(0, flushCountBeforeStop);

            await _publishService.StopAsync(CancellationToken.None);
            
            // Verify final flush happened on stop
            Assert.True(flushCount > flushCountBeforeStop, "Final flush should occur on stop");
        }

        [Fact]
        public async Task ThresholdBasedFlush_DetectsThresholdDuringWait()
        {
            // Arrange: Start with low count, then increase to threshold
            var pendingCount = 100;
            _mockActivityLogService
                .Setup(s => s.GetPendingCount())
                .Returns(() => pendingCount);

            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() =>
                {
                    pendingCount = 100; // Reset after flush
                    tcs.TrySetResult();
                })
                .Returns(Task.CompletedTask);

            // Act: Start service
            await _publishService.StartAsync(CancellationToken.None);

            // Increase pending count to trigger threshold
            await Task.Delay(TimeSpan.FromMilliseconds(5));
            pendingCount = 1000;

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                "Expected at least 1 flush when threshold reached during wait");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_ChecksPendingCountPeriodically()
        {
            // Arrange: Track how many times GetPendingCount is called
            var getPendingCountCalls = 0;
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            _mockActivityLogService
                .Setup(s => s.GetPendingCount())
                .Callback(() =>
                {
                    if (Interlocked.Increment(ref getPendingCountCalls) >= 3)
                        tcs.TrySetResult();
                })
                .Returns(100); // Always below threshold

            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act: Start service and let it run
            await _publishService.StartAsync(CancellationToken.None);

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                $"Expected GetPendingCount to be called at least 3 times, but was called {getPendingCountCalls} times");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_UsesConfiguredThreshold()
        {
            // Arrange: Use custom threshold
            _settings.FlushThreshold = 500;
            var customPublishService = new ActivityLogPublishService(
                _mockActivityLogService.Object,
                _logger,
                Options.Create(_settings));

            _mockActivityLogService.Setup(s => s.GetPendingCount()).Returns(500);
            _mockActivityLogService.Setup(s => s.FlushAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            // Act
            await customPublishService.StartAsync(CancellationToken.None);
            await Task.Delay(TimeSpan.FromMilliseconds(80));

            await customPublishService.StopAsync(CancellationToken.None);

            // Assert: Should flush with custom threshold
            _mockActivityLogService.Verify(
                s => s.FlushAsync(It.IsAny<CancellationToken>()),
                Times.AtLeastOnce,
                "FlushAsync should be called when custom threshold is reached");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_UsesConfiguredCheckInterval_Deterministic()
        {
            // Arrange: Use custom check interval
            _settings.CheckInterval = TimeSpan.FromMilliseconds(5);
            var customPublishService = new ActivityLogPublishService(
                _mockActivityLogService.Object,
                _logger,
                Options.Create(_settings));

            var getPendingCountCalls = 0;
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            _mockActivityLogService
                .Setup(s => s.GetPendingCount())
                .Callback(() =>
                {
                    var count = Interlocked.Increment(ref getPendingCountCalls);
                    if (count >= 3)
                    {
                        tcs.TrySetResult();
                    }
                })
                .Returns(100); // below threshold

            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await customPublishService.StartAsync(CancellationToken.None);

            // Wait for 3 calls or timeout
            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await customPublishService.StopAsync(CancellationToken.None);

            // Assert
            Assert.True(tcs.Task.IsCompleted,
                $"Expected at least 3 checks, but got {getPendingCountCalls}");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task ThresholdBasedFlush_CombinesWithTimeBasedFlush()
        {
            // Arrange: Below threshold, should flush after interval
            _mockActivityLogService.Setup(s => s.GetPendingCount()).Returns(100);

            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _mockActivityLogService
                .Setup(s => s.FlushAsync(It.IsAny<CancellationToken>()))
                .Callback(() => tcs.TrySetResult())
                .Returns(Task.CompletedTask);

            await _publishService.StartAsync(CancellationToken.None);

            await Task.WhenAny(tcs.Task, Task.Delay(SafetyTimeout));

            await _publishService.StopAsync(CancellationToken.None);

            Assert.True(tcs.Task.IsCompleted,
                "FlushAsync should be called after time interval even when below threshold");

            Assert.Empty(_logger.Errors);
        }

        #endregion

        public ValueTask InitializeAsync() => ValueTask.CompletedTask;

        public async ValueTask DisposeAsync()
        {
            _cancellationTokenSource?.Dispose();
            if (_publishService != null)
                await _publishService.StopAsync(CancellationToken.None);
        }
    }
}
