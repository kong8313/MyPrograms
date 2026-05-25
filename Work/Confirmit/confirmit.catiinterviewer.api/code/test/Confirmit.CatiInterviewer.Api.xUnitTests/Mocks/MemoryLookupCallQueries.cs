using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryLookupCallQueries : ILookupCallQueries
    {
        private readonly MemoryCallQueries _memoryCallQueries;
        private readonly TestContext _context;

        public MemoryLookupCallQueries(MemoryCallQueries memoryCallQueries,
            TestContext context)
        {
            _memoryCallQueries = memoryCallQueries;
            _context = context;
        }

        public Task<LookupCall> LookupCallForAutomaticModeAsync(int companyId, int personId)
        {
            var call = _memoryCallQueries.Calls.Values.FirstOrDefault(x => IsCallAvaiableForPerson(x, personId));

            var lookupCall = PrepareLookupCall(call);

            return Task.FromResult(lookupCall);
        }

        private bool IsCallAvaiableForPerson(Call call, int personId)
        {
            var person = _context.Persons.Values.First(x => x.Id == personId);
            var groups = person.Data.MemberOfGroups
                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => _context.PersonGroups[x])
                .ToArray();

            if (call.CallState != Confirmit.NetCore.Cati.Framework.Common.CallState.Scheduled ||
                call.DialType != person.Data.DialType ||
                call.ResourceType != CallExplicitType.Survey &&
                (call.Resource != personId && groups.All(x => x.Id != call.Resource)))
                return false;

            return true;
        }

        public Task<LookupCall> LookupCallForSurveyAssignmentModeAsync(int companyId, int personId, int surveyId)
        {
            var call = _memoryCallQueries.Calls.Values.FirstOrDefault(x => IsCallAvaiableForPerson(x, personId) && x.SurveyId == surveyId);

            var lookupCall = PrepareLookupCall(call);

            return Task.FromResult(lookupCall);
        }

        public Task<LookupCall> LookupCallForSurveyAssignmentModeClusteredAsync(int companyId, int personId, int surveyId)
        {
            return LookupCallForSurveyAssignmentModeAsync(companyId, personId, surveyId);
        }

        public Task<LookupCall> LookupCallForManualModeAsync(int companyId, int personId, int surveyId, int interviewId)
        {
            var call = _memoryCallQueries.Calls.Values.FirstOrDefault(x => IsCallAvaiableForPerson(x, personId) && x.SurveyId == surveyId && x.InterviewId == interviewId);

            var lookupCall = PrepareLookupCall(call);

            return Task.FromResult(lookupCall);
        }

        private LookupCall PrepareLookupCall(Call call)
        {
            if (call == null) return null;

            var result = new LookupCall()
            {
                SurveyId = call.SurveyId,
                InterviewId = call.InterviewId,
                CallId = call.Id
            };

            call.CallState = CallState.InterviewInProgress;

            return result;
        }
    }
}
