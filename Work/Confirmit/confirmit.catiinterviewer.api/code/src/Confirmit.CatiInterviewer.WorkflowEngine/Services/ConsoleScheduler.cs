using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class ConsoleScheduler : IScheduler
    {
        protected readonly ITimeService TimeService;
        protected readonly Queue<TaskDescription> TaskDescriptions = new Queue<TaskDescription>();
        protected readonly Queue<IEvent> Events = new Queue<IEvent>();

        public ConsoleScheduler(ITimeService timeService)
        {
            TimeService = timeService;
        }

        public DateTime GetUtcNow()
        {
            return TimeService.GetUtcNow();
        }

        public void Schedule(string name, Func<IDispatcher, Task> taskBuilder)
        {
            TaskDescriptions.Enqueue(new TaskDescription(name, taskBuilder));
        }

        public void Schedule(IEvent evt)
        {
            Events.Enqueue(evt);
        }

        public void RunTasks(ITaskExecutor taskExecutor, IDispatcher dispatcher)
        {
            while (TaskDescriptions.TryDequeue(out var task))
            {
                taskExecutor.Execute(task.Name, () => BuildTask(dispatcher, task));
            }
        }

        protected virtual Task BuildTask(IDispatcher dispatcher, TaskDescription taskDescription)
        {
            return taskDescription.Builder(dispatcher);
        }

        public (ConsoleState, List<IEvent>) ReduceEvents(ConsoleState state)
        {
            var events = new List<IEvent>();

            while (Events.TryDequeue(out var evt))
            {
                events.Add(evt);
                state = new ConsoleController().Reduce(state, evt, this);
            }

            return (state, events);
        }
    }
}