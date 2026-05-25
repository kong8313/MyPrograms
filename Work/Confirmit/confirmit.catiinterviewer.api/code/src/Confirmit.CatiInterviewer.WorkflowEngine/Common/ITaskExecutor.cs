using System;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface ITaskExecutor
    {
        void Execute(string name, Func<Task> task);
    }
}