using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IActivityLogQueries
    {
        Task BulkInsertActivityLogsAsync(List<ActivityLogEntry> entries, CancellationToken cancellationToken);
    }
}
