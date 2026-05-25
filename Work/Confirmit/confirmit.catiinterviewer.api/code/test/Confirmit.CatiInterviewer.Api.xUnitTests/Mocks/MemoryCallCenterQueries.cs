using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryCallCenterQueries : ICallCenterQueries
    {
        private readonly TestContext _context;

        public MemoryCallCenterQueries(TestContext context)
        {
            _context = context;
        }

        public Task<CallCenterInfo> GetAsync(int companyId, int callCenterId)
        {
            var callCenter = _context.CallCenter.Values.Single(x => x.Id == callCenterId);
            var dialerIds = new List<int>();
            if (callCenter.Data.Dialer != null)
            {
                dialerIds.AddRange(_context.Dialers.Values.Select(x => x.Id).Where(x => callCenter.Data.Dialer.Contains(x.ToString())));
            }

            return Task.FromResult(new CallCenterInfo()
            {
                Id = callCenter.Id,
                Name = callCenter.Data.Name,
                DialerIds = dialerIds.ToArray(),
            });

        }
    }
}
