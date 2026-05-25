using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class StartPlaybackEvent : IEventWithDescription
    {
        public string SoundFileName { get; set; }
        public bool StartPlaybackAutomatically { get; set; }
        public string Description => $"StartPlayback[SoundFileName={SoundFileName}, StartPlaybackAutomatically={StartPlaybackAutomatically}]";
    }
}
