using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class CallCenterService : ICallCenterService
    {
        private readonly ICallCenterQueries _callCenterQueries;

        public CallCenterService(ICallCenterQueries callCenterQueries)
        {
            _callCenterQueries = callCenterQueries;
        }

        public async Task<CallCenterInfo> GetAsync(int companyId, int callCenterId)
        {
            return await _callCenterQueries.GetAsync(companyId, callCenterId);
        }
    }
}
