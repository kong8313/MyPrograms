using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface IScheduler
    {
        DateTime GetUtcNow();
        void Schedule(string name, Func<IDispatcher, Task> taskBuilder);
        void Schedule(IEvent evt);
    }

    public static class SchedulerExtensions{
        public static void Schedule<TArg1>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, Task> taskBuilder, TArg1 arg1)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1));
        }

        public static void Schedule<TArg1, TArg2>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, TArg2, Task> taskBuilder, TArg1 arg1, TArg2 arg2)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1, arg2));
        }

        public static void Schedule<TArg1, TArg2, TArg3>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, TArg2, TArg3, Task> taskBuilder, TArg1 arg1, TArg2 arg2, TArg3 arg3)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1, arg2, arg3));
        }

        public static void Schedule<TArg1, TArg2, TArg3, TArg4>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, TArg2, TArg3, TArg4, Task> taskBuilder, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1, arg2, arg3, arg4));
        }

        public static void Schedule<TArg1, TArg2, TArg3, TArg4, TArg5>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, TArg2, TArg3, TArg4, TArg5, Task> taskBuilder, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1, arg2, arg3, arg4, arg5));
        }

        public static void Schedule<TArg1, TArg2, TArg3, TArg4, TArg5, TAgr6>(this IScheduler scheduler, string name, Func<IDispatcher, TArg1, TArg2, TArg3, TArg4, TArg5, TAgr6, Task> taskBuilder, TArg1 arg1, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5, TAgr6 arg6)
        {
            scheduler.Schedule(name, (dispatcher) => taskBuilder(dispatcher, arg1, arg2, arg3, arg4, arg5, arg6));
        }

        public static void Schedule(this IScheduler scheduler, Message message)
        {
            scheduler.Schedule(new MessageEvent() { Message = message });
        }
    }
}