using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public interface ICompanyQueries
    {
        Task<List<int>> GetAllConfirmitCompanyIds();

        Task<bool> IsConfirmitCompanyExist(int companyId);

        Task<bool> IsCatiInstanceExist(int companyId);

        Task<List<int>> GetCatiInstanceIds();
    }
}