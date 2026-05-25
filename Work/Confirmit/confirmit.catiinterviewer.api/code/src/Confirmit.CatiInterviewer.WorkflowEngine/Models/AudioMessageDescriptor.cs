namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class AudioMessageDescriptor
    {
        public AudioSourceType Type { get; set; }
        
        public string Source { get; set; }
        
        /// <summary>
        /// Number of repeats. Possible value null, 0 and int.MaxValue.
        /// 0 or null  mean do not repeat (play message once).
        /// int.MaxValue means looping.
        /// </summary>
        public int? RepeatCount { get; set; }
    }
}
