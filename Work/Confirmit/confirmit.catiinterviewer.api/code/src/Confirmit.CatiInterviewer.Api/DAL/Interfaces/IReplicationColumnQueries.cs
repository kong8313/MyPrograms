using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IReplicationColumnQueries
    {
        Task<IEnumerable<ReplicationColumn>> GetBySurveyId(int companyId, int surveyId);
    }
}
