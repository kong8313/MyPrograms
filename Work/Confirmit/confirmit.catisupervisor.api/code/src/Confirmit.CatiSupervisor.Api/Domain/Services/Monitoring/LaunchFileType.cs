using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public enum LaunchFileType
    {
        /// <summary>
        /// Live monitoring start file.
        /// </summary>
        LiveMonitoring = 0,

        /// <summary>
        /// Deferred monitoring start file.
        /// </summary>
        DeferredMonitoring = 1,

        /// <summary>
        /// Offline monitoring start file.
        /// </summary>
        OfflineMonitoring = 2
    }
}
