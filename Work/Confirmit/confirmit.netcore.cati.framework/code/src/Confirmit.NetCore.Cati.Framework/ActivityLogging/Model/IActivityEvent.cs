namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    /// <summary>
    /// Provides the common methods for all activity log events.
    /// </summary>
    public interface IActivityEvent
    {
        /// <summary>
        /// Finishes the activity event and stops the event duration counter.
        /// </summary>
        void Finish();

        /// <summary>
        /// Determines whether this event is currently measuring the duration.
        /// </summary>
        /// <returns>
        /// <c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </returns>
        bool IsRunning();
    }
}
