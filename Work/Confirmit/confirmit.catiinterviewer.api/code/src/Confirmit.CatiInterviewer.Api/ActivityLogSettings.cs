using System;

namespace Confirmit.CatiInterviewer.Api
{
    /// <summary>
    /// Settings controlling periodic flushing of activity log entries to the database.
    /// </summary>
    public class ActivityLogSettings
    {
        /// <summary>
        /// Enables background publishing of activity logs. If false, the hosted service does not start.
        /// </summary>
        public bool Enabled { get; set; } = true;
        
        /// <summary>
        /// Maximum time between flushes. The publishing loop forces a flush when this interval elapses.
        /// </summary>
        public TimeSpan FlushInterval { get; set; } = TimeSpan.FromSeconds(60);
        
        /// <summary>
        /// Number of queued entries that triggers an early flush before <see cref="FlushInterval"/> elapses.
        /// </summary>
        public int FlushThreshold { get; set; } = 1000;

        /// <summary>
        /// How often the publishing loop checks queue size/time to decide to flush.
        /// </summary>
        public TimeSpan CheckInterval { get; set; } = TimeSpan.FromSeconds(1);
    }
}
