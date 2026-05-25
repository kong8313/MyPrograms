using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs
{
    public class CallCenterRepositoryStub : ICallCenterRepository
    {
        public Task<CallCenter> GetDefaultCallCenter(int companyId)
        {
            return Task.FromResult(new CallCenter(1, "Call Center", 1));
        }
    }
}