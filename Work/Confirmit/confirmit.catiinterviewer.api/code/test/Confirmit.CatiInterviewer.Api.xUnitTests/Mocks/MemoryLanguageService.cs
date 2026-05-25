using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryLanguageService : ILanguageService
    {
        private readonly TestContext _context;
        public int GetSurveyLanguagesRequestsCount = 0;
        public MemoryLanguageService(TestContext context)
        {
            _context = context;
        }
        public Task<List<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId)
        {
            var languages = _context.Surveys.Values.FirstOrDefault(x => x.ProjectId == projectId).Data.Languages.ToList();
            if (!languages.Any())
            {
                languages.Add(new Language()
                {
                    Id = 1,
                    Name = "TestLanguage",
                    IsDefault = true
                });
            }

            GetSurveyLanguagesRequestsCount++;
            return Task.FromResult(languages.Select(ConvertFromLanguageToLanguageInfo).ToList());
        }

        public static LanguageInfo ConvertFromLanguageToLanguageInfo(Language language)
        {
            return new LanguageInfo
            {
                Id = language.Id,
                Name = language.Name,
                IsDefault = language.IsDefault
            };
        }
    }
}
