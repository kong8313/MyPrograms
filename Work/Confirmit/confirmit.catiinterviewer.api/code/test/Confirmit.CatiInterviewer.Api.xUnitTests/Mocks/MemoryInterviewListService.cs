using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryInterviewListService : IInterviewListService
    {
        public Task<InterviewList> GetSurveyInterviews(int companyId, string projectId, int personId, AssignmentListMode personAssignmentMode, DialType dialType, Dictionary<string, string> parameters)
        {
            return Task.FromResult(new InterviewList());
        }
    }
}
