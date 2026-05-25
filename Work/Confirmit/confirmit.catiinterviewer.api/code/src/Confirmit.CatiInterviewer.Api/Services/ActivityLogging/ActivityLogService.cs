using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services.ActivityLogging
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly IActivityLogQueries _activityLogQueries;
        private readonly ILogger<ActivityLogService> _logger;
        private readonly ConcurrentDictionary<Guid, ActivityLogEntry> _pendingEntries;

        public ActivityLogService(
            IActivityLogQueries activityLogQueries,
            ILogger<ActivityLogService> logger)
        {
            _activityLogQueries = activityLogQueries;
            _logger = logger;
            _pendingEntries = new ConcurrentDictionary<Guid, ActivityLogEntry>();
        }

        public void LogActivity(ActivityLogEntry entry)
        {
            if (entry == null)
            {
                _logger.LogWarning("Attempted to log null activity entry");
                return;
            }

            // Set server name to current machine name if not already set
            if (string.IsNullOrEmpty(entry.ServerName))
            {
                entry.ServerName = Environment.MachineName;
            }

            var key = Guid.NewGuid();
            _pendingEntries.TryAdd(key, entry);
        }

        public async Task FlushAsync(CancellationToken cancellationToken)
        {
            if (_pendingEntries.IsEmpty)
            {
                return;
            }

            var entries = new List<ActivityLogEntry>(_pendingEntries.Count);
            foreach (var kvp in _pendingEntries)
            {
                if (_pendingEntries.TryRemove(kvp.Key, out var entry))
                {
                    entries.Add(entry);
                }
            }

            if (entries.Count == 0)
            {
                return;
            }

            try
            {
                await _activityLogQueries.BulkInsertActivityLogsAsync(entries, cancellationToken);
                _logger.LogDebug("Successfully flushed {Count} activity log entries to database", entries.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to flush {Count} activity log entries to database", entries.Count);
            }
        }

        public int GetPendingCount()
        {
            return _pendingEntries.Count;
        }
    }
}
