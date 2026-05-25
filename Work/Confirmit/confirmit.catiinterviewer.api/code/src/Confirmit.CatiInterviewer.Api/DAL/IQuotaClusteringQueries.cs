using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public interface IQuotaClusteringQueries
    {
        Task<bool> IncrementLiveInterviewsCountForQuotaCell(int companyId, int surveyId, int callId, bool force);
    }
}