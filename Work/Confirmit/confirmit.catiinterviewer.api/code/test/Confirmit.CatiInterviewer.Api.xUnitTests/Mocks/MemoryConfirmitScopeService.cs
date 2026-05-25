using System;
using Confirmit.NetCore.Common;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    internal class MemoryConfirmitScopeContext : IConfirmitScopeContext
    {
        public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
        public string InitiatingService { get; set; }
        public string ReferrerService { get; set; }
        public string ApplicationName { get; } = "Confirmit.CatiInterviewer.Api";
        public bool CorrelationIdExists { get; } = false;
    }
}