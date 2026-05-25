using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer
{
    public class DialerMethod<TParams, TResult>
    {
        public List<TParams> History { get; } = new List<TParams>();
        public Func<DialerSimulator, TParams, Task<TResult>> Behavior { get; private set; }
        public DialerSimulator Simulator { get; set; }

        public DialerMethod(DialerSimulator simulator, Func<DialerSimulator, TParams, Task<TResult>> defaultBehavior)
        {
            Simulator = simulator;
            Behavior = defaultBehavior;
        }

        public List<TParams> Init()
        {
            Behavior = (s, a) => Task.FromResult(default(TResult));

            return History;
        }

        public List<TParams> Init(Func<DialerSimulator, TParams, Task<TResult>> behavior)
        {
            Behavior = behavior;

            return History;
        }

        public async Task<TResult> ExecuteAsync(TParams parameters)
        {
            History.Add(parameters);
            return await Behavior(Simulator, parameters);
        }

        public TParams Last => History.LastOrDefault();
    }
}