using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryRespondentsService : IRespondentsService
    {
        private readonly TestContext _context;
        private readonly MemoryInterviewQueries _memoryInterviewQueries;

        public MemoryRespondentsService(TestContext context,
            MemoryInterviewQueries memoryInterviewQueries)
        {
            _context = context;
            _memoryInterviewQueries = memoryInterviewQueries;
        }

        public Task<string> GetRespondentVariableValue(string projectId, int id, string variable)
        {
            return Task.FromResult(default(string));
        }

        public Task<int?> AddRespondent(string projectId, Respondent respondent)
        {
            var survey = _context.Surveys.Values.First(x => x.ProjectId == projectId);
            if (!survey.Data.IsAddingRespondentsSuccessfulInRespondentsService)
            {
                return null;
            }

            var random = new Random();
            var interview = new Interview()
            {
                Tag = $"{survey.Tag}.I{random.Next()}"
            };

            return Task.FromResult(_memoryInterviewQueries.AddInterview(survey.Tag, interview));
        }

        public Task<string> GetRespondentLanguageValue(int companyId, string projectId, int id)
        {
            return GetRespondentVariableValue(projectId, id, "language");
        }
    }
}
