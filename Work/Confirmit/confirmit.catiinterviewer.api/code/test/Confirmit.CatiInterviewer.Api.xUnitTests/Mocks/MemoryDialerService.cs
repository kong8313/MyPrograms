using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryDialerService : IDialerService
    {
        public static bool IsCustomIvrPipelineSupported { get; set; }
        private readonly TestContext _context;

        public MemoryDialerService(TestContext context)
        {
            _context = context;
        }

        public Task<bool> DoesDialerSupportSoftphoneIntegration(int companyId, int dialerId)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DoesDialerSupportCustomIvrPipeline(int companyId, int dialerId)
        {
            return Task.FromResult(IsCustomIvrPipelineSupported);
        }

        public async Task<bool> IsDialerInitializedAndAvailable(int companyId, int dialerId)
        {
            var dialer = await GetDialerByIdAsync(companyId, dialerId);
            return dialer.IsActive && dialer.DialerOperationalStateNotification;
        }

        public Task<DialerInfo> GetDialerByIdAsync(int companyId, int dialerId)
        {
            var dialer = _context.Dialers.Values.SingleOrDefault(x => x.Id == dialerId)?.Data;
            if (dialer == null) return Task.FromResult<DialerInfo>(null);
            
            return Task.FromResult(new DialerInfo()
            {
                DialerOperationalStateNotification = dialer.IsConnected,
                DialType = dialer.DialType,
                Id = dialer.Id,
                IsActive = dialer.IsActive
            });
        }

        public Task<bool> IsDialerConnectedAsync(DialType dialType, int dialerId)
        {
            var dialer = _context.Dialers.Values.SingleOrDefault(x => /*x.Id == dialerId &&*/ (DialType)x.Data.DialType == dialType);
            var isConnected = dialer?.Data.IsConnected ?? false;
            return Task.FromResult(isConnected);
        }
    }
}
