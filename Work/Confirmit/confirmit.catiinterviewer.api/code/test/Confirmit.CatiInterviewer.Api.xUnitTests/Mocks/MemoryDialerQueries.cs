using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryDialerQueries : IDialerQueries
    {
        private readonly TestContext _context;
        private readonly DialerInfo[] _dialers;

        public MemoryDialerQueries(TestContext context)
        {
            _context = context;
            _dialers = context.Dialers.Select(x => new DialerInfo()
            {
                Id = x.Value.Id,
                DialType = x.Value.Data.DialType,
                IsActive = x.Value.Data.IsActive,
                DialerOperationalStateNotification = x.Value.Data.IsConnected
            }).ToArray();

        }

        public Task<DialerInfo> GetAsync(int companyId, int dialerId)
        {
            return Task.FromResult(_dialers.SingleOrDefault(x => x.Id == dialerId));
        }

        public Task<DialerConfigurationParameters> GetDialerConfigurationParameters(int companyId, int dialerId)
        {
            var dialer = _context.Dialers.Values.Single(x => x.Id == dialerId).Data;
            return Task.FromResult(new DialerConfigurationParameters(
                dialer.SupportedPersonModes,
                dialer.IsDynamicExtensionNumberAllowedForLocalAgents,
                dialer.IsDynamicExtensionNumberAllowedForRemoteAgents,
                dialer.IsToggleAgentListensToPlaybackOrRespondentSupported,
                dialer.IsPauseOrResumePlaybackSupported,
                dialer.IsHangUpSupported,
                dialer.IsReloginNeededOnCampaignChange
            ));
        }

        public Task<DialerInfo[]> GetAllAsync(int companyId)
        {
            return Task.FromResult(_dialers.OrderBy(x => x.Id).ToArray());
        }

        public Task<int?> GetActiveDialerIdForSurveyAsync(int companyId, int surveyId, DialType dialType, int[] dialerIds)
        {
            var availableDialers = _dialers.OrderBy(x => x.Id).Where(x => x.IsActive && x.DialType == dialType).Select(x => x.Id);
            
            if (dialerIds.Length > 0)
            {
                return Task.FromResult((int?)availableDialers.Intersect(dialerIds).FirstOrDefault());
            }
            return Task.FromResult((int?)availableDialers.FirstOrDefault());
        }
    }
}
