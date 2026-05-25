using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Dialer;
using DialerCommon;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class DialerInfoService
    {
        private readonly IDialerInfoRepository _dialersRepository;

        public DialerInfoService(IDialerInfoRepository dialersRepository)
        {
            _dialersRepository = dialersRepository;
        }

        public async Task<DialerFeatures> GetSupportedFeatures(int companyId, int dialerId)
        {
            var dialerFeatures = (await _dialersRepository.GetSupportedFeatures(companyId, dialerId)) ?? new DialerFeatures();

            var overridenFeatures = await _dialersRepository.GetOverridenFeatures(companyId, dialerId);

            var dfProperties = typeof(DialerFeatures).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in dfProperties)
            {
                var value = overridenFeatures.FirstOrDefault(x => x.Name == property.Name);
                if (value != null)
                    property.SetValue(dialerFeatures, value.Value);
            }
            return dialerFeatures;
        }
    }
}