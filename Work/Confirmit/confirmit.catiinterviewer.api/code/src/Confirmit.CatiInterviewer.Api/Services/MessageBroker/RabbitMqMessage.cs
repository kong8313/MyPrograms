using System;
using System.Diagnostics;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker
{
    public record RabbitMqMessage(
        string Exchange,
        object Message,
        string CorrelationId,
        string Topic,
        string TypeName,
        int? CompanyId = null,
        int? PersonId = null)
    {
        private readonly Stopwatch _waitTime = Stopwatch.StartNew();
        
        public TimeSpan WaitTime => _waitTime.Elapsed;
    }
}
