using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ILoginGroupQueries
    {
        Task TryDeleteByPersonIdAsync(int companyId, int personId);
    }
}
