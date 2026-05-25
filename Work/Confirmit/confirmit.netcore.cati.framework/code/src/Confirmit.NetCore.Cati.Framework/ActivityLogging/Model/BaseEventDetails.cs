using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Serialization;
using YamlDotNet.Serialization;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    public class BaseEventDetails : IEventDetails
    {
        [XmlArrayItem(ElementName = "T")]
        public List<string> Timings { get; set; }
        [XmlArrayItem(ElementName = "M")]
        public List<string> Messages { get; set; }

        public const int DefaultMinimumTimingToIgnoreInMs = 50;

        /// <summary>
        /// Provides the ability to record custom timings.
        /// </summary>
        private readonly Stopwatch _timingsStopWatch = new Stopwatch();

        public BaseEventDetails()
        {
            Timings = new List<string>();
            Messages = new List<string>();
            _timingsStopWatch.Start();
        }

        public void AddTiming(string timingName, int minimumTimingToIgnore = DefaultMinimumTimingToIgnoreInMs)
        {
            var timing = _timingsStopWatch.ElapsedMilliseconds;

            if (timing > minimumTimingToIgnore)
            {
                // Restarting only if we logged time not to loose less than milliseconds periods
                _timingsStopWatch.Restart();

                Timings.Add(timingName + ": " + timing);
            }
        }

        public void AddMessage(string message)
        {
            Messages.Add(message);
        }

        [XmlIgnore]
        [YamlIgnore]
        public Stopwatch Timer
        {
            get { return _timingsStopWatch; }
        }
    }
}