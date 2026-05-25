using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public class TaskDescription
    {
        public string Name { get; set; }
        public Func<IDispatcher, Task> Builder { get; set; }

        public TaskDescription(string name, Func<IDispatcher, Task> builder)
        {
            Name = name;
            Builder = builder;
        }
    }
}