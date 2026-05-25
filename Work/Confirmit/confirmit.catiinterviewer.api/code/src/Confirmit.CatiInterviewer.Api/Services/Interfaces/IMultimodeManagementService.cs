using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using MultimideManagmentService;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IMultimodeManagementService
    {
        Task ScheduleInterviewAsync(SchedulingScriptExecutionParameters parameters);
        Task<bool> IsTimeInShiftAsync(string projectId, int timezoneId, DateTime dateTime);
        Task AddRespondentFromConsoleAsync(string projectId, int respondentId, int personId);
        Task SaveAlternativeNumberAsync(int surveyId, int interviewId, string newPhoneNumber);
        Task<string> GetInterviewVariableValueAsync(string projectId, int interviewId, string variableName);
    }
}

namespace MultimideManagmentService
{
    public partial class ManagementServiceClient : IMultimodeManagementService
    {

    }
}
