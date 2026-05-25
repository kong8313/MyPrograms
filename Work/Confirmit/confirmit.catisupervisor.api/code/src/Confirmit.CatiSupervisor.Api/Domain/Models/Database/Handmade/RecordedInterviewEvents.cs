using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class RecordedInterviewEvents
    {
        public byte[] EventsFile { get; set; }
        public bool HasAudio { get; set; }
        public DateTime ServerTimeUtc { get; set; }
        public DateTime ClientTimeUtc { get; set; }
    }
}
