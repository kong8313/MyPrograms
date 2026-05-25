using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IActivityLogService
    {
        void LogActivity(ActivityLogEntry entry);
        Task FlushAsync(CancellationToken cancellationToken);
        int GetPendingCount();
    }
}
