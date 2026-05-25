using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryAuthoringService : IAuthoringService
    {
        private readonly TestContext _context;

        public MemoryAuthoringService(TestContext context)
        {
            _context = context;
        }

        public Task<int> GetMaximumCatiInterviewers(int companyId)
        {
            return Task.FromResult(_context.Company.Data.MaxConcurrentInterviewers);
        }

        public Task<IEnumerable<InterviewHistoryEntry>> GetInterviewHistoryWithValidBackTo(string projectId, string respondentIdentity, int languageId, string domain)
        {
            return Task.FromResult(new List<InterviewHistoryEntry>() as IEnumerable<InterviewHistoryEntry>);
        }

        public Task<IEnumerable<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId)
        {
            throw new System.NotImplementedException();
        }
    }
}
