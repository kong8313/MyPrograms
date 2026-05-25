using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using SupervisorService;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemorySupervisorService : ISupervisorService
    {
        public List<string> CalledMethods = new List<string>();

        public Task<bool> ScheduleAsync()
        {
            return Task.FromResult(true);
        }

        public Task LockPersonBySupervisorAsync(int personId)
        {
            throw new System.NotImplementedException();
        }

        public Task ForceCallDeliveryAsync()
        {
            return Task.CompletedTask;
        }

        public Task<TerminateTaskByPersonResponse> TerminateTaskByPersonAsync(int personSid, SupervisorService.CallOutcome? explicitIts)
        {
            throw new System.NotImplementedException();
        }

        public Task<SupervisorService.GetDialerSupportedFeaturesResponse> GetDialerSupportedFeaturesAsync(int dialerId)
        {
            throw new System.NotImplementedException();
        }

        public Task<StartMonitorResponse> StartMonitorAsync(string supervisorName, int interviewerId, string telephoneNumber)
        {
            throw new System.NotImplementedException();
        }

        public Task<StopMonitorResponse> StopMonitorAsync(string supervisorName, int interviewerId)
        {
            CalledMethods.Add("StopMonitor");
            return Task.FromResult(new StopMonitorResponse());
        }
    }
}
