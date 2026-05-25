using Confirmit.Common;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Dialer;
using DialerCommon;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs
{
    internal class DialerInfoRepositoryStub : IDialerInfoRepository
    {
        private readonly Dictionary<int, DialerFeatures> _supportedFeatures;
        private readonly List<(int Id, DialerFeature Features)> _overridenFeatures;

        public DialerInfoRepositoryStub()
        {
            _supportedFeatures = new Dictionary<int, DialerFeatures>();
            _overridenFeatures = new List<(int, DialerFeature)>();
        }

        public void AddSupportedFeatures(int dialerId, DialerFeatures features)
        {
            _supportedFeatures[dialerId] = features;
        }

        public void OverrideFeature(int dialerId, string feature, bool value)
        {
            var existingFeature = _overridenFeatures.FirstOrDefault(f => f.Id == dialerId && f.Features.Name == feature);
            if (existingFeature.Features != null)
            {
                existingFeature.Features.Value = value;
            }
            else
            {
                _overridenFeatures.Add((dialerId, new DialerFeature { Name = feature, Value = value }));
            }
        }

        public Task<List<DialerFeature>> GetOverridenFeatures(int companyId, int dialerId)
        {
            var dialerOverridenFeatures = _overridenFeatures.Where(f => f.Id == dialerId).Select(f => f.Features).ToList();
            return Task.FromResult(dialerOverridenFeatures);
        }

        public Task<DialerFeatures> GetSupportedFeatures(int companyId, int dialerId)
        {
            _supportedFeatures.TryGetValue(dialerId, out var dialerSupportedFeatures);
            return Task.FromResult(dialerSupportedFeatures);
        }
    }
}
