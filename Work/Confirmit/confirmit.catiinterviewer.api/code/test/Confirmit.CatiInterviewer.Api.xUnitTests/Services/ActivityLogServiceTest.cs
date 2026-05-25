using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Moq;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Services
{
    public class ActivityLogServiceTest
    {
        private readonly Mock<IActivityLogQueries> _mockActivityLogQueries;
        private readonly MemoryLogger<ActivityLogService> _logger;
        private readonly ActivityLogService _activityLogService;

        public ActivityLogServiceTest()
        {
            _mockActivityLogQueries = new Mock<IActivityLogQueries>();
            _logger = new MemoryLogger<ActivityLogService>();
            _activityLogService = new ActivityLogService(_mockActivityLogQueries.Object, _logger);
        }

        [Fact]
        public async Task LogActivity_ValidEntry_AddsToQueue()
        {
            var entry = CreateTestEntry();

            _activityLogService.LogActivity(entry);

            // Verify entry was actually queued by flushing and checking BulkInsert was called
            await _activityLogService.FlushAsync(CancellationToken.None);

            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(
                    It.Is<List<ActivityLogEntry>>(entries => 
                        entries.Count == 1 && 
                        entries.First().EventTypeId == entry.EventTypeId),
                    It.IsAny<CancellationToken>()),
                Times.Once,
                "Entry should be added to queue and flushed");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public void LogActivity_NullEntry_LogsWarning()
        {
            _activityLogService.LogActivity(null);

            Assert.Contains(_logger.Warnings, w => w.Contains("null activity entry"));
        }

        [Fact]
        public void LogActivity_SetsServerName_WhenNotProvided()
        {
            var entry = CreateTestEntry();
            entry.ServerName = null;

            _activityLogService.LogActivity(entry);

            Assert.NotNull(entry.ServerName);
            Assert.Equal(Environment.MachineName, entry.ServerName);
        }

        [Fact]
        public void LogActivity_PreservesServerName_WhenProvided()
        {
            var entry = CreateTestEntry();
            entry.ServerName = "CustomServer";

            _activityLogService.LogActivity(entry);

            Assert.Equal("CustomServer", entry.ServerName);
        }

        [Fact]
        public async Task FlushAsync_NoEntries_DoesNotCallBulkInsert()
        {
            await _activityLogService.FlushAsync(CancellationToken.None);

            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(It.IsAny<List<ActivityLogEntry>>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task FlushAsync_WithEntries_CallsBulkInsert()
        {
            var entry1 = CreateTestEntry();
            var entry2 = CreateTestEntry();
            entry2.EventTypeId = 1002;

            _activityLogService.LogActivity(entry1);
            _activityLogService.LogActivity(entry2);

            await _activityLogService.FlushAsync(CancellationToken.None);

            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(
                    It.Is<List<ActivityLogEntry>>(entries => entries.Count == 2),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task FlushAsync_Success_ClearsQueue()
        {
            var entry = CreateTestEntry();
            _activityLogService.LogActivity(entry);

            await _activityLogService.FlushAsync(CancellationToken.None);

            // Verify queue was cleared by flushing again and checking no bulk insert
            await _activityLogService.FlushAsync(CancellationToken.None);

            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(It.IsAny<List<ActivityLogEntry>>(), It.IsAny<CancellationToken>()),
                Times.Once,
                "Second flush should not call BulkInsert because queue was cleared");

            Assert.Empty(_logger.Errors);
        }

        [Fact]
        public async Task FlushAsync_Exception_LogsError()
        {
            _mockActivityLogQueries
                .Setup(q => q.BulkInsertActivityLogsAsync(It.IsAny<List<ActivityLogEntry>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            var entry = CreateTestEntry();
            _activityLogService.LogActivity(entry);

            await _activityLogService.FlushAsync(CancellationToken.None);

            Assert.Contains(_logger.Errors, e => e.Contains("Failed to flush"));
        }

        [Fact]
        public async Task FlushAsync_MultipleFlushes_ProcessesAllEntries()
        {
            var entry1 = CreateTestEntry();
            entry1.EventTypeId = 1001;
            _activityLogService.LogActivity(entry1);
            await _activityLogService.FlushAsync(CancellationToken.None);

            var entry2 = CreateTestEntry();
            entry2.EventTypeId = 1002;
            _activityLogService.LogActivity(entry2);
            await _activityLogService.FlushAsync(CancellationToken.None);

            // Verify each flush processed exactly one entry
            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(
                    It.Is<List<ActivityLogEntry>>(entries => entries.Count == 1),
                    It.IsAny<CancellationToken>()),
                Times.Exactly(2),
                "Each flush should process exactly one entry");

            // Verify first flush had entry1
            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(
                    It.Is<List<ActivityLogEntry>>(entries => 
                        entries.Any(e => e.EventTypeId == 1001)),
                    It.IsAny<CancellationToken>()),
                Times.Once,
                "First flush should contain entry1");

            // Verify second flush had entry2
            _mockActivityLogQueries.Verify(
                q => q.BulkInsertActivityLogsAsync(
                    It.Is<List<ActivityLogEntry>>(entries => 
                        entries.Any(e => e.EventTypeId == 1002)),
                    It.IsAny<CancellationToken>()),
                Times.Once,
                "Second flush should contain entry2");
        }

        private ActivityLogEntry CreateTestEntry()
        {
            return new ActivityLogEntry
            {
                EventTypeId = 1001,
                EventTypeName = "test_event",
                CompanyId = 123,
                InterviewerSid = 456,
                StartTime = DateTime.UtcNow,
                FinishTime = DateTime.UtcNow.AddSeconds(1),
                Duration = 1000,
                SurveyId = 789,
                ProjectId = "p123456789",
                PhoneNumber = "1234567890",
                InterviewId = 111,
                Details = "<Details><Key>Value</Key></Details>"
            };
        }
    }
}
