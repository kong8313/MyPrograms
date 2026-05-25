using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class SurveyPermissionManager : ISurveyPermissionManager
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IProjectsClient _projectsClient;
        private readonly ICompaniesClient _companiesClient;
        private readonly IUserSurveyPermissionQueries _userSurveyPermissionQueries;
        private readonly ActivityLogService _activityLogService;
        private const int SuperviseCatiProjectPermissionId = 42;
        private const int AccessModeReadPermissionId = 1;

        public SurveyPermissionManager(IUserInfoProvider userInfoProvider, IProjectsClient projectsClient, 
            IUserSurveyPermissionQueries userSurveyPermissionQueries, ActivityLogService activityLogService,
            ICompaniesClient companiesClient)
        {
            _userInfoProvider = userInfoProvider;
            _projectsClient = projectsClient;
            _userSurveyPermissionQueries = userSurveyPermissionQueries;
            _activityLogService = activityLogService;
            _companiesClient = companiesClient;
        }

        public async Task InitUserSurveyPermissions()
        {
            var evt = new InitUserSurveyPermissionsEvent();

            var permission = GetSurveyAccessPermissionId();

            var allowedSurveys = await GetProjects(permission);
            evt.AddTiming("GetProjects");

            await _userSurveyPermissionQueries.WriteUserSurveyPermissionToDb(allowedSurveys);
            evt.AddTiming("WriteUserSurveyPermissionToDb");
            evt.Details.AllowedSurveys = allowedSurveys;

            evt.Finish();
            await _activityLogService.SaveAsync(evt);
        }

        public async Task<bool> CheckExplicitPermission(string projectId, CheckProjectPermissionRequirement requirement)
        {
            var permissions = await _projectsClient.GetProjectPermissionsAsync(projectId);

            var res = requirement.SurveyAccessLevel <= permissions.AccessLevel;

            if (requirement.SuperviseCati)
                res &= permissions.ObjectPermissions.Contains(ProjectObjectPermission.SuperviseCati);

            return res;
        }

        public async Task<bool> CheckProjectPermission(int companyId, string projectId)
        {
            var permission = GetSurveyAccessPermissionId();

            var projects = await _projectsClient.GetProjectById(companyId, projectId, permission);

            return projects.Content.Count > 0;
        }
        

        private int GetSurveyAccessPermissionId()
        {
            var userHasImplicitPermissions = _userInfoProvider.HasAccessToAllSurveysInNativeCompany;

            return userHasImplicitPermissions ? AccessModeReadPermissionId : SuperviseCatiProjectPermissionId;
        }

        private async Task<string[]> GetProjects(int permission)
        {
            var result = new List<Project>();
            int count;
            const int pageSize = 1000; // 1000 is a maximum page size currently allowed
            var page = 1;
            
            var companyIds = _userInfoProvider.CompanyId.ToString();
            var childCompanies = await _companiesClient.GetChildCompanies(_userInfoProvider.CompanyId);
            companyIds = string.Join(",", new[] { companyIds }.Concat(childCompanies.Select(c => c.Id.ToString())));
            do
            {
                var projectsRequest = await _projectsClient.GetProjects(companyIds, permission, (page - 1) * pageSize, pageSize);
                await projectsRequest.EnsureSuccessStatusCodeAsync();
                
                result.AddRange(projectsRequest.Content);
                count = projectsRequest.Content.Count;
                page++;
            } while (count == pageSize);

            return result.Select(x => x.ProjectId).ToArray();
        }
    }

    public interface ISurveyPermissionManager
    {
        Task InitUserSurveyPermissions();
        Task<bool> CheckExplicitPermission(string projectId, CheckProjectPermissionRequirement requirement);
        Task<bool> CheckProjectPermission(int companyId, string projectId);
    }
}