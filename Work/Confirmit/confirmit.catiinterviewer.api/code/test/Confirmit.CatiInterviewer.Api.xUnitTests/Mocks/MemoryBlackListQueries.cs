using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryBlacklistQueries : IBlacklistQueries
    {
        private readonly TestContext _context;
        private readonly BlacklistItem[] _blackListItems;
        private readonly MemoryInterviewQueries _memoryInterviewQueries;

        public MemoryBlacklistQueries(TestContext context,
            MemoryInterviewQueries memoryInterviewQueries)
        {
            _context = context;
            _memoryInterviewQueries = memoryInterviewQueries;
            _blackListItems = context.BlackListItems.Select(x => new BlacklistItem()
            {
                TelephoneNumber = x.Value.Data.TelephoneNumber,
                Type = x.Value.Data.Type
            }).ToArray();
        }

        public Task<bool> IsBlacklistEnabled(int companyId, int surveyId)
        {
            return Task.FromResult(_context.Surveys.Single(x => x.Value.SurveyId == surveyId).Value.Data.IsTelephoneBlacklistSupported);
        }

        public Task<bool> IsTelephoneNumberInBlacklist(int companyId, int surveyId, int interviewId)
        {
            var interview =
                   _memoryInterviewQueries.Interviews.SingleOrDefault(x =>
                       x.InterviewId == interviewId && x.SurveyId == surveyId);

            if (interview == null)
            {
                return Task.FromResult(false);
            }

            return Task.FromResult(_blackListItems.Any(x =>
                                           IsNumberInBlacklist(x.Type, x.TelephoneNumber, interview.PhoneNumber)));
        }

        public Task<bool> IsTelephoneNumberInBlacklist(int companyId, string telephoneNumper)
        {
            return Task.FromResult(_blackListItems.Any(x =>
                                       IsNumberInBlacklist(x.Type, x.TelephoneNumber, telephoneNumper)));
        }

        private bool IsNumberInBlacklist(BlacklistPatternType type, string numberToCheckWith, string numberToCheck)
        {
            return (numberToCheck == numberToCheckWith && type == BlacklistPatternType.Equal) || (numberToCheck.StartsWith(numberToCheckWith) && type == BlacklistPatternType.StartWith);
        }
    }
}
