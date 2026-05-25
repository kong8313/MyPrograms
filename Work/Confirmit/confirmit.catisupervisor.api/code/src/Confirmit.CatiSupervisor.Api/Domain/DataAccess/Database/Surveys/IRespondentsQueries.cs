using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys
{
    public interface IRespondentsQueries
    {
        Task<int> GetRespondentsNumber(string projectId);
        Task<int> GetCatiInterviewsNumber(string projectId);
    }
}