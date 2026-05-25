using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Models;

namespace Confirmit.CatiSupervisor.Api.Services
{
    public class GlobalSearchService : IGlobalSearchService
    {
        private readonly SurveysQueries _surveysQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly ISchedulingScriptQueries _schedulingScriptQueries;
        private readonly IExtendedStatusesQueries _extendedStatusesQueries;
        private IUserInfoProvider _userInfoProvider;

        public GlobalSearchService(
            SurveysQueries surveysQueries,
            InterviewersQueries interviewersQueries,
            ISchedulingScriptQueries schedulingScriptQueries,
            IExtendedStatusesQueries extendedStatusesQueries,
            IUserInfoProvider userInfoProvider)
        {
            _surveysQueries = surveysQueries;
            _interviewersQueries = interviewersQueries;
            _schedulingScriptQueries = schedulingScriptQueries;
            _extendedStatusesQueries = extendedStatusesQueries;
            _userInfoProvider = userInfoProvider;
        }

        public async Task<GlobalSearchResultsDto> SearchAsync(int companyId, string userName, int callCenterId, string searchText)
        {
            var results = new GlobalSearchResultsDto();  
            var escapedSearch = EscapeSearchText(searchText);
            
            var isAdmin = _userInfoProvider.HasPermission(SystemPermissions.SystemAdministrate) 
                          || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSupervisorAdmin) 
                          || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiAdministrate);
            var emptyResulTask = Task.FromResult(new List<GlobalSearchResultDto>());

            // Search in parallel for better performance
            var surveyTask = isAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseSurveys) ? SearchSurveysAsync(companyId, userName, callCenterId, escapedSearch) : emptyResulTask;
            var interviewerTask = isAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseInterviewers) ? SearchInterviewersAsync(companyId, callCenterId, escapedSearch) : emptyResulTask;
            //Passing not escaped search text because SP doesn't support ESCAPE
            var interviewerGroupTask =  isAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseInterviewers) ? SearchInterviewerGroupsAsync(companyId, callCenterId, searchText) : emptyResulTask;
            var scriptTask = isAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseScheduling) ? SearchSchedulingScriptsAsync(companyId, escapedSearch) : emptyResulTask;
            var extendedStatusGroupTask = isAdmin || _userInfoProvider.HasPermission(SystemPermissions.SystemCatiSuperviseResources) ? SearchExtendedStatusGroupsAsync(escapedSearch) : emptyResulTask;

            await Task.WhenAll(surveyTask, interviewerTask, interviewerGroupTask, scriptTask, extendedStatusGroupTask);

            results.Surveys = surveyTask.Result;
            results.Interviewers = interviewerTask.Result;
            results.InterviewerGroups = interviewerGroupTask.Result;
            results.SchedulingScripts = scriptTask.Result;
            results.ExtendedStatusGroups = extendedStatusGroupTask.Result;

            return results;
        }

        private async Task<List<GlobalSearchResultDto>> SearchSurveysAsync(int companyId, string userName, int callCenterId, string searchText)
        {
            var surveys = await _surveysQueries.SearchAsync(companyId, userName, callCenterId, searchText);
            return surveys.Select(s => new GlobalSearchResultDto
            {
                Id = s.Name,
                Name = s.Description,
                InternalId = s.Sid,
            }).ToList();
        }

        private async Task<List<GlobalSearchResultDto>> SearchInterviewersAsync(int companyId, int callCenterId, string searchText)
        {
            var interviewers = await _interviewersQueries.SearchAsync(companyId, callCenterId, searchText);
            return interviewers.Select(i => new GlobalSearchResultDto
            {
                Id = i.Name,
                Name = i.Description,
                InternalId = i.Sid,
            }).ToList();
        }
        
        private async Task<List<GlobalSearchResultDto>> SearchInterviewerGroupsAsync(int companyId, int callCenterId, string searchText)
        {
            var interviewers = await _interviewersQueries.SearchGroupsAsync(companyId, callCenterId, searchText);
            return interviewers.Select(i => new GlobalSearchResultDto
            {
                Id = i.Name,
                Name = i.Description,
                InternalId = i.Sid
            }).ToList();
        }

        private async Task<List<GlobalSearchResultDto>> SearchSchedulingScriptsAsync(int companyId, string searchText)
        {
            var scripts = await _schedulingScriptQueries.SearchAsync(companyId, searchText);
            return scripts.Select(s => new GlobalSearchResultDto
            {
                Id = s.Name,
                Name = s.IsLaunched ? "Launched" : "Not launched",
                InternalId = s.ScheduleId
            }).ToList();
        }

        private async Task<List<GlobalSearchResultDto>> SearchExtendedStatusGroupsAsync(string searchText)
        {
            var statuses = await _extendedStatusesQueries.SearchAsync(searchText);
            return statuses.Select(s => new GlobalSearchResultDto
            {
                Id = s.Name,
                Name = "",
                InternalId = s.Id
            }).ToList();
        }

        private static string EscapeSearchText(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return input
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");
        }
    }
}