using Confirmit.Cati.Agent.Domain.Services;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    public class StubICatiAvailabilityChecker : ICatiAvailabilityChecker
    {
        public bool ReturnValueForIsAvailableMethod { get; }
        public int IsAvailableCallCount { get; private set; }

        public StubICatiAvailabilityChecker(bool returnValueForIsAvailableMethod)
        {
            ReturnValueForIsAvailableMethod = returnValueForIsAvailableMethod;
        }

        public bool IsAvailable()
        {
            IsAvailableCallCount++;
            return ReturnValueForIsAvailableMethod;
        }
    }
}