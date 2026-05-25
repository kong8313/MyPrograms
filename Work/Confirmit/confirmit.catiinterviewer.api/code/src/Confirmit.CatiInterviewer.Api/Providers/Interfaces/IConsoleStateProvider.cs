using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.Api.Providers.Interfaces
{
    public interface IConsoleStateProvider
    {
        Task<ConsoleState> GetAsync(int companyId, int personId);

    }
}
