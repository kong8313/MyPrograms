using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class FrozenTimeService : ITimeService
    {
        public DateTime GetUtcNow()
        {
            return UtcNow;
        }

        public DateTime UtcNow { get; set; }

        /// <remarks>Example: SetUtcNow("2020-02-02T10:00:00Z")</remarks>
        public void SetUtcNow(string utcNow)
        {
            UtcNow = DateTime.Parse(utcNow);
        }

        public void Shift(TimeSpan offset)
        {
            UtcNow = UtcNow.Add(offset);
        }

        /// <remarks>Example: Shift("00:10:00")</remarks>
        public void Shift(string offset)
        {
            UtcNow = UtcNow.Add(TimeSpan.Parse(offset));
        }
    }
}