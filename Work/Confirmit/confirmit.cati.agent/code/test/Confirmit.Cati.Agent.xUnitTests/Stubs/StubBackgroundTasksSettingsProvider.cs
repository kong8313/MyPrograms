using System;
using Confirmit.Cati.Agent.Infrastructure.Settings;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    internal class StubBackgroundTasksSettingsProvider : IBackgroundTasksSettingsProvider
    {
        public Func<int, bool> IsSuspendedFunc { get; set; } = _ => false;
        public bool IsCompanySuspended(int companyId) => IsSuspendedFunc(companyId);
    }
}
