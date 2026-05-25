using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.NetCore.Cati.Framework.Common;
using MultimideManagmentService;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryMultimodeManagementService : IMultimodeManagementService
    {
        private readonly TestContext _context;
        private readonly MemoryCallQueries _memoryCallQueries;

        public List<SurveyVariableArgs> SurveyVariables { get; set; } = new List<SurveyVariableArgs>();

        public MemoryMultimodeManagementService(TestContext context, MemoryCallQueries memoryCallQueries)
        {
            _context = context;
            _memoryCallQueries = memoryCallQueries;
        }

        public Func<int, int, SchedulingScriptExecutionParameters, bool> OnCompleteInterviewFunc;

        public Task ScheduleInterviewAsync(SchedulingScriptExecutionParameters parameters)
        {
            var deleteCall = OnCompleteInterviewFunc?.Invoke(_context.Company.Id, parameters.InterviewId, parameters);

            var call = _memoryCallQueries.Calls.Values.Single(x =>
                x.InterviewId == parameters.InterviewId
                && x.SurveyId == parameters.SurveySid);

            if (deleteCall != null && (bool)deleteCall)
            {
                call.CallState = CallState.ToBeDeleted;
            }
            return Task.CompletedTask;
        }

        public Func<int, DateTime, bool> GetTimeInShiftHandler = (timezoneId, dateTime) => true;


        public Task<bool> IsTimeInShiftAsync(string projectId, int timezoneId, DateTime dateTime)
        {
            return Task.FromResult(GetTimeInShiftHandler(timezoneId, dateTime));
        }

        public Task AddRespondentFromConsoleAsync(string projectId, int respondentId, int personId)
        {
            return Task.CompletedTask;
        }

        public Task SaveAlternativeNumberAsync(int surveyId, int interviewId, string newPhoneNumber)
        {
            SurveyVariables.Add(new SurveyVariableArgs() { InterviewId = interviewId, SurveyId = surveyId, VariableName = "AlternativeNumber", Value = newPhoneNumber });
            return Task.CompletedTask;
        }

        public Task<string> GetInterviewVariableValueAsync(string projectId, int interviewId, string variableName)
        {
            return Task.FromResult(SurveyVariables.FirstOrDefault(
                x => x.VariableName == variableName
                && x.InterviewId == interviewId
                && x.SurveyId == Converter.ProjectId2CampaingId(projectId))?.Value);
        }
    }
}
