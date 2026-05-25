using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Survey = Confirmit.CatiInterviewer.Api.DAL.Models.Survey;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemorySurveyQueries : ISurveyQueries
    {
        private readonly TestContext _context;

        public MemorySurveyQueries(TestContext context)
        {
            _context = context;
        }

        public Task<Survey> GetAsync(int companyId, int surveyId)
        {
            if (_context.Company.Id != companyId)
                return null;

            var survey = _context.Surveys.Where(x => x.Value.SurveyId == surveyId)
                .Select(x => x.Value).FirstOrDefault();

            return Task.FromResult(Convert(survey));
        }

        public Survey Convert(SurveyRef survey)
        {
            if (survey == null)
                return null;

            return new Survey()
            {
                Id = survey.SurveyId,
                Name = survey.Data.Name,
                ProjectId = survey.ProjectId,
                AutoStartRecording = survey.Data.AutoStartRecording,
                State = survey.Data.Open ? SurveyState.Open : SurveyState.Closed,
                DialingMode = survey.Data.DialingMode,
                IsWholeInterviewRecordingEnabled = survey.Data.IsWholeInterviewRecordingEnabled
            };
        }

        public Task<Survey> GetAsync(int companyId, string projectId)
        {
            var survey = _context.Surveys.Where(x => x.Value.ProjectId == projectId).Select(x => x.Value)
                .FirstOrDefault();

            return Task.FromResult(Convert(survey));
        }

        public Task<IEnumerable<Survey>> GetSurveysByIdsAsync(int companyId, IEnumerable<int> surveyIds)
        {
            return null;
        }

        public Task<IEnumerable<Survey>> GetOpenedSurveysForInterviewer(int companyId, int personId)
        {
            var person = _context.Persons.Values.Single(x => x.Id == personId);

            return Task.FromResult(_context.Surveys.Where(x => x.Value.Data.Open && x.Value.Data.Assigns.Split(",").Contains(person.Tag))
                .OrderBy(x => x.Key)
                .Select(x => Convert(x.Value)));
        }

        Dictionary<CallOutcome, int> extendedStatus2Priority = new Dictionary<CallOutcome, int>()
        {
            { CallOutcome.Appointment, 1000 },
            { CallOutcome.InternalTransfer, 2000 }
        };

        private string GetExtendedStatusName(int extendedStatus)
        {
            if (extendedStatus > 30 && extendedStatus < 1000)
                return $"Custom{extendedStatus - 30}";

            return ((CallOutcome)extendedStatus).ToString();
        }

        public Task<ExtendedStatusInfo> GetExtendedStatusAsync(int companyId, int stateGroupId, int extendedStatus)
        {
            if (extendedStatus < 1)
                return Task.FromResult<ExtendedStatusInfo>(null);
            
            return Task.FromResult(new ExtendedStatusInfo
            {
                StateId = extendedStatus,
                StateGroupId = stateGroupId,
                Priority = extendedStatus2Priority.ContainsKey((CallOutcome)extendedStatus) ? extendedStatus2Priority[(CallOutcome)extendedStatus] : 1,
                Name = GetExtendedStatusName(extendedStatus)
            });
        }

        public Task<(int defaultLanguageId, IReadOnlySet<int> surveyLanguageIds)> GetLanguages(int companyId, string projectId)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> GetRespondentLanguageId(int companyId, string projectId, int respondentId)
        {
            return null;
        }

        public Task<int> GetTotalInterviewsByITS(int companyId, int surveyId, CallOutcome callOutcome)
        {
            throw new System.NotImplementedException();
        }

        public Task<AggregatedSurveyStats> GetAggregatedSurveyMetrics(int companyId, int surveyId)
        {
            throw new System.NotImplementedException();
        }

        public Task<int?> GetSurveyTarget(int companyId, int surveyId)
        {
            throw new System.NotImplementedException();
        }
    }
}
