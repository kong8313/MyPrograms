using Confirmit.NetCore.Cati.Framework.Services.Dialer;
using DialerCommon;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public interface IDialerInfoRepository
    {
        Task<List<DialerFeature>> GetOverridenFeatures(int companyId, int dialerId);
        Task<DialerFeatures> GetSupportedFeatures(int companyId, int dialerId);
    }
}