using System;
using System.Diagnostics;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    /// <summary>
    /// Provides the common methods and fields for all management activity log events.
    /// </summary>
    public abstract class ManagementActivityEvent<TDetails> : BaseManagementActivityEvent<TDetails>, IManagementActivityEvent where TDetails : ManagementActivityEventDetails, new()
    {
        /// <summary>
        /// Provides the ability to measure the duration of the event activity.
        /// </summary>
        private readonly Stopwatch _stopWatch = new Stopwatch();

        private TimeSpan? _customDuration;

        /// <summary>
        /// Gets or sets the duration of activity event.
        /// </summary>
        public TimeSpan Duration
        {
            get => _customDuration ?? _stopWatch.Elapsed;
            set => _customDuration = value;
        }
        
        public string DetailsXml => DetailsToXml();

        public string DetailsYaml => DetailsToYaml();

        /// <summary>
        /// Initializes a new instance of the ManagementActivityEvent class.
        /// Starts the activity duration counter.
        /// </summary>
        protected ManagementActivityEvent(ManagementEventCategory category): base(category)
        {
            StartTime = DateTime.UtcNow;

            _stopWatch.Start();
        }

        /// <summary>
        /// Finishes the activity event and stops the event duration counter.
        /// </summary>
        public void Finish()
        {
            _stopWatch.Stop();
        }

        /// <summary>
        /// Determines whether this event is currently measuring the duration.
        /// </summary>
        /// <returns>
        /// <c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </returns>
        public bool IsRunning()
        {
            return _stopWatch.IsRunning;
        }

        public void AddTiming(string timingName)
        {
            Details.AddTiming(timingName);
        }
    }
}