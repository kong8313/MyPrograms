using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public interface ICallCenterRepository
    {
        Task<CallCenter> GetDefaultCallCenter(int companyId);
    }
}