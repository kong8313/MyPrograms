using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IInterviewListService
    {
        Task<InterviewList> GetSurveyInterviews(int companyId, string projectId, int personId,
            AssignmentListMode personAssignmentMode, DialType dialType, Dictionary<string, string> parameters);
    }
}
