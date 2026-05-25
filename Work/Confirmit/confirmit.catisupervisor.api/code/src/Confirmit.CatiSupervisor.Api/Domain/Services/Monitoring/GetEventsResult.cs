using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public class GetEventsResult
    {
        public List<MonitoringEvent> Events { get; set; }
        public string ErrorMessage { get; set; }
    }
}
