namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    public interface IEventDetails
    {
        void AddTiming(string timingName, int minimumTimingToIgnore = BaseEventDetails.DefaultMinimumTimingToIgnoreInMs);
        void AddMessage(string message);
    }
}