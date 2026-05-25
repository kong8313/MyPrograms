using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IConsoleStateReducer
    {
        Task<ConsoleState> GetAsync(int companyId, int personId);
        Task<ConsoleState> ReduceAsync(int companyId, int personId, Func<ConsoleState, ConsoleState> reducer);
    }
}
